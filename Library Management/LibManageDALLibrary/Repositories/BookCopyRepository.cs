using LibManageDALLibrary.Contexts;
using LibManageDALLibrary.Interfaces;
using LibManageModelLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace LibManageDALLibrary.Repositories
{
    public class BookCopyRepository : IBookCopyRepository
    {
        private readonly LibraryContext _context;
        public BookCopyRepository()
        {
            _context = new LibraryContext();
        }
        public BookCopy AddBookCopy(BookCopy copy)
        {
            _context.BookCopies.Add(copy);
            _context.SaveChanges();
            return copy;
        }
        public BookCopy UpdateBookCopy(BookCopy copy)
        {
            _context.BookCopies.Update(copy);
            _context.SaveChanges();
            return copy;
        }
        public BookCopy GetBookCopyById(int copyId)
        {
            return _context.BookCopies
                           .Include(c => c.Book)
                           .FirstOrDefault(c => c.CopyId == copyId);
        }

        public BookCopy GetAvailableCopyByBookId(int bookId)
        {
            return _context.BookCopies
                           .Include(c => c.Book)
                           .FirstOrDefault(c => c.BookId == bookId && c.Status == LibManageModelLibrary.Enums.BookCopyStatus.Available);
        }

        public ICollection<BookCopy> GetAllBookCopies()
        {
            return _context.BookCopies
                           .Include(c => c.Book)
                           .ToList();
        }
    }
}