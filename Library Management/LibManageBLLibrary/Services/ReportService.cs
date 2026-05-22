using LibManageBLLibrary.Interfaces;
using LibManageDALLibrary.Interfaces;
using LibManageDALLibrary.Repositories;
using LibManageModelLibrary.Enums;
using LibManageModelLibrary.Models;

namespace LibManageBLLibrary.Services
{
    public class ReportService : IReportService
    {
        private readonly IBorrowingRepository _borrowingRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IFinePaymentRepository _finePaymentRepository;

        public ReportService()
        {
            _borrowingRepository = new BorrowingRepository();
            _bookRepository = new BookRepository();
            _memberRepository = new MemberRepository();
            _finePaymentRepository = new FinePaymentRepository();
        }

        public ICollection<Borrowing> GetBorrowedBooks()
        {
            return _borrowingRepository.GetAllBorrowings()
                                       .Where(b => b.Status == BorrowStatus.Borrowed)
                                       .ToList();
        }

        public ICollection<Borrowing> GetBorrowedBooksByMember(int memberId)
        {
            return _borrowingRepository.GetMemberActiveBorrowings(memberId);
        }

        public ICollection<Borrowing> GetOverdueBooks()
        {
            return _borrowingRepository.GetOverdueBooks();
        }

        public ICollection<Member> GetMembersWithPendingFines()
        {
            var pendingFines = _finePaymentRepository.GetAllPendingFines();
            var members = pendingFines.Select(f => f.Member)
                                      .Where(m => m != null)
                                      .Distinct()
                                      .ToList();
            return members!;
        }

        public ICollection<Book> GetMostBorrowedBooks(int top = 5)
        {
            return _bookRepository.GetMostBorrowedBooks(top);
        }

        public ICollection<Book> GetAvailableBooksByCategory(int categoryId)
        {
            var books = _bookRepository.GetBooksByCategory(categoryId);
            return books.Where(b => b.BookCopies.Any(bc => bc.Status == LibManageModelLibrary.Enums.BookCopyStatus.Available))
                        .ToList();
        }

        public ICollection<Borrowing> GetMemberBorrowingHistory(int memberId)
        {
            return _borrowingRepository.GetMemberBorrowingHistory(memberId);
        }
    }
}
