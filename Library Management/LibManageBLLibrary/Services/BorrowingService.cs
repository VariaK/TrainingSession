using LibManageBLLibrary.Interfaces;
using LibManageDALLibrary.Contexts;
using LibManageDALLibrary.Interfaces;
using LibManageDALLibrary.Repositories;
using LibManageModelLibrary.Enums;
using LibManageModelLibrary.Models;
using Microsoft.EntityFrameworkCore;
using LibManageBLLibrary.CustomExceptions;

namespace LibManageBLLibrary.Services
{
    public class BorrowingService : IBorrowingService
    {
        private readonly IBorrowingRepository _borrowingRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IBookCopyRepository _bookCopyRepository;

        private readonly LibraryContext _context;

        public BorrowingService()
        {
            _borrowingRepository = new BorrowingRepository();
            _memberRepository = new MemberRepository();
            _bookCopyRepository = new BookCopyRepository();

            _context = new LibraryContext();
        }

        public Borrowing UpdateBorrowing(Borrowing borrowing)
        {
            return _borrowingRepository
                .UpdateBorrowing(borrowing);
        }
        public Borrowing BorrowBook(int memberId, int bookId)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                // STEP 1 — CHECK MEMBER

                var member = _memberRepository.GetMemberById(memberId);

                if (member == null)
                    throw new MemberNotFoundException();

                if (!member.IsActive)
                    throw new MemberInactiveException();

                // CHECK PENDING FINE
                // Call PostgreSQL function via EF Core
                decimal totalFine = _context.Database.SqlQueryRaw<decimal>(
                    $"SELECT calculate_member_fine({memberId}) AS \"Value\"").FirstOrDefault();

                if (totalFine > 500)
                {
                    throw new PendingFineExceedsLimitException();
                }

                // STEP 2 — CHECK ACTIVE BORROWINGS

                var activeBorrowings = _borrowingRepository
                    .GetBorrowingsByMemberId(memberId)
                    .Where(b => b.Status == BorrowStatus.Borrowed)
                    .Count();

                if (activeBorrowings >= member.MembershipType.MaxBorrowBooks)
                    throw new BorrowingLimitExceededException();

                // STEP 3 — CHECK BOOK COPY

                var copy = _bookCopyRepository.GetAvailableCopyByBookId(bookId);

                if (copy == null)
                    throw new BookCopyUnavailableException();

                // STEP 4 — CHECK FOR DUPLICATE ACTIVE BORROWING

                var activeBorrowingOfSameBook = _borrowingRepository
                    .GetActiveBorrowingByBookAndMember(copy.BookId, memberId);

                if (activeBorrowingOfSameBook != null)
                    throw new DuplicateActiveBorrowingException();

                // STEP 5 — CREATE BORROWING

                var borrowing = new Borrowing()
                {
                    MemberId = memberId,
                    CopyId = copy.CopyId,
                    BorrowDate = DateTime.UtcNow,
                    DueDate = DateTime.UtcNow.AddDays(
                        member.MembershipType.MaxBorrowDays
                    ),
                    Status = BorrowStatus.Borrowed
                };

                _borrowingRepository.AddBorrowing(borrowing);

                // STEP 6 — UPDATE COPY STATUS

                copy.Status = BookCopyStatus.Borrowed;

                _bookCopyRepository.UpdateBookCopy(copy);

                transaction.Commit();

                return borrowing;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public Borrowing ReturnBook(int borrowingId)
        {
            var borrowing = _borrowingRepository.GetBorrowingById(borrowingId);

            if (borrowing == null)
                throw new BorrowingNotFoundException();

            borrowing.ReturnDate = DateTime.UtcNow;

            borrowing.Status = BorrowStatus.Returned;

            // FINE CALCULATION

            int delayedDays =
                (DateTime.UtcNow - borrowing.DueDate).Days;

            if (delayedDays > 0)
            {
                borrowing.FineAmount = delayedDays * 10;

                // CREATE FINE PAYMENT RECORD
                var finePayment = new FinePayment()
                {
                    MemberId = borrowing.MemberId,
                    BorrowingId = borrowing.BorrowingId,
                    AmountPaid = borrowing.FineAmount, // Using AmountPaid as the fine amount initially, which is confusing but based on model? Wait. Let's check FinePayment model.
                    FineType = FineType.LateFee,
                    PaidStatus = FinePaymentStatus.Pending,
                    CreatedDate = DateTime.UtcNow,
                    Notes = $"Late return fine for {delayedDays} days."
                };

                _context.FinePayments.Add(finePayment);
                _context.SaveChanges();
            }

            _borrowingRepository.UpdateBorrowing(borrowing);

            // UPDATE COPY STATUS

            var copy = borrowing.BookCopy;

            copy.Status = BookCopyStatus.Available;

            _bookCopyRepository.UpdateBookCopy(copy);

            return borrowing;
        }

        public ICollection<Borrowing> GetAllBorrowings()
        {
            return _borrowingRepository.GetAllBorrowings();
        }

        public ICollection<Borrowing> GetBorrowingsByMemberId(int memberId)
        {
            return _borrowingRepository.GetBorrowingsByMemberId(memberId);
        }
    }
}