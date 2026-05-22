using LibManageDALLibrary.Contexts;
using LibManageDALLibrary.Interfaces;
using LibManageModelLibrary.Enums;
using LibManageModelLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace LibManageDALLibrary.Repositories
{
    public class BorrowingRepository : IBorrowingRepository
    {
        private readonly LibraryContext _context;

        public BorrowingRepository()
        {
            _context = new LibraryContext();
        }

        public Borrowing AddBorrowing(Borrowing borrowing)
        {
            _context.Borrowings.Add(borrowing);
            _context.SaveChanges();
            return borrowing;
        }

        public Borrowing UpdateBorrowing(Borrowing borrowing)
        {
            _context.Borrowings.Update(borrowing);
            _context.SaveChanges();
            return borrowing;
        }

        public Borrowing GetBorrowingById(int borrowingId)
        {
            return _context.Borrowings
                           .Include(b => b.Member)
                           .Include(b => b.BookCopy)
                           .ThenInclude(bc => bc.Book)
                           .FirstOrDefault(b => b.BorrowingId == borrowingId);
        }

        public ICollection<Borrowing> GetAllBorrowings()
        {
            return _context.Borrowings
                           .Include(b => b.Member)
                           .Include(b => b.BookCopy)
                           .ThenInclude(bc => bc.Book)
                           .OrderBy(b => b.BorrowingId)
                           .ToList();
        }

        public ICollection<Borrowing> GetBorrowingsByMemberId(int memberId)
        {
            return _context.Borrowings
                           .Include(b => b.BookCopy)
                           .ThenInclude(bc => bc.Book)
                           .Where(b => b.MemberId == memberId)
                           .OrderBy(b => b.BorrowingId)
                           .ToList();
        }

        public ICollection<Borrowing> GetOverdueBooks()
        {
            return _context.Borrowings
                           .Include(b => b.Member)
                           .Include(b => b.BookCopy)
                           .ThenInclude(bc => bc.Book)
                           .Where(b => b.Status == BorrowStatus.Borrowed && b.DueDate < DateTime.UtcNow)
                           .OrderBy(b => b.BorrowingId)
                           .ToList();
        }

        public ICollection<Borrowing> GetMemberActiveBorrowings(int memberId)
        {
            return _context.Borrowings
                           .Include(b => b.BookCopy)
                           .ThenInclude(bc => bc.Book)
                           .Where(b => b.MemberId == memberId && b.Status == BorrowStatus.Borrowed)
                           .OrderBy(b => b.BorrowingId)
                           .ToList();
        }

        public ICollection<Borrowing> GetMemberBorrowingHistory(int memberId)
        {
            return _context.Borrowings
                           .Include(b => b.BookCopy)
                           .ThenInclude(bc => bc.Book)
                           .Where(b => b.MemberId == memberId)
                           .OrderByDescending(b => b.BorrowDate)
                           .ToList();
        }

        public Borrowing GetActiveBorrowingByBookAndMember(int bookId, int memberId)
        {
            return _context.Borrowings
                           .Include(b => b.BookCopy)
                           .ThenInclude(bc => bc.Book)
                           .FirstOrDefault(b => 
                               b.MemberId == memberId &&
                               b.BookCopy.BookId == bookId &&
                               b.Status == BorrowStatus.Borrowed);
        }
    }
}