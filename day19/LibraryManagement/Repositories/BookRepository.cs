using LibraryManagement.Contexts;
using LibraryManagement.Models;

namespace LibraryManagement.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryDbContext _context;

        public BookRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public Book AddBook(Book book)
        {
            _context.Books.Add(book);

            _context.SaveChanges();

            return book;
        }

        public ICollection<Book> GetAllBooks()
        {
            return _context.Books.ToList();
        }

        public Book? GetBookById(int id)
        {
            return _context.Books.FirstOrDefault(b => b.BookId == id);
        }

        public ICollection<Book> SearchBooks(string title)
        {
            return _context.Books
                .Where(b => b.Title.Contains(title))
                .ToList();
        }
    }
}