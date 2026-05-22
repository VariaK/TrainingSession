using LibManageDALLibrary.Contexts;
using LibManageDALLibrary.Interfaces;
using LibManageModelLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace LibManageDALLibrary.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryContext _context;

        public BookRepository()
        {
            _context = new LibraryContext();
        }

        public Book AddBook(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
            return book;
        }

        public Book UpdateBook(Book book)
        {
            _context.Books.Update(book);
            _context.SaveChanges();
            return book;
        }

        public Book DeleteBook(int bookId)
        {
            var book = GetBookById(bookId);

            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }

            return book;
        }

        public Book GetBookById(int bookId)
        {
            return _context.Books.Include(b => b.Category)
                            .FirstOrDefault(b => b.BookId == bookId);
        }

        public ICollection<Book> GetAllBooks()
        {
            return _context.Books
                           .Include(b => b.Category)
                           .Include(b => b.BookCopies)
                           .OrderBy(b => b.BookId)
                           .ToList();
        }

        public ICollection<Book> GetBooksByCategory(int categoryId)
        {
            return _context.Books
                           .Include(b => b.Category)
                           .Include(b => b.BookCopies)
                           .Where(b => b.CategoryId == categoryId)
                           .OrderBy(b => b.BookId)
                           .ToList();
        }

        public ICollection<Book> SearchBooks(string searchTerm)
        {
            return _context.Books
                           .Include(b => b.Category)
                           .Include(b => b.BookCopies)
                           .Where(b => b.Title.Contains(searchTerm) || b.Author.Contains(searchTerm) || (b.Category != null && b.Category.Category_Name.Contains(searchTerm)))
                           .OrderBy(b => b.BookId)
                           .ToList();
        }

        public ICollection<Book> GetMostBorrowedBooks(int top = 5)
        {
            return _context.Books
                           .Include(b => b.Category)
                           .Include(b => b.BookCopies)
                           .ThenInclude(bc => bc.Borrowings)
                           .OrderByDescending(b => b.BookCopies.Sum(bc => bc.Borrowings.Count))
                           .Take(top)
                           .ToList();
        }
    }
}