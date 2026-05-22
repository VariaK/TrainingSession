using LibManageBLLibrary.Interfaces;
using LibManageDALLibrary.Interfaces;
using LibManageDALLibrary.Repositories;
using LibManageModelLibrary.Models;
using LibManageDALLibrary.Contexts;
using Microsoft.EntityFrameworkCore;
using LibManageBLLibrary.CustomExceptions;

namespace LibManageBLLibrary.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IBookCopyRepository _bookCopyRepository;
        private readonly LibraryContext _context;

        public BookService()
        {
            _bookRepository = new BookRepository();
            _bookCopyRepository = new BookCopyRepository();
            _context = new LibraryContext();
        }

        public Book AddBook(Book book)
        {
            return _bookRepository.AddBook(book);
        }

        public Book UpdateBook(Book book)
        {
            return _bookRepository.UpdateBook(book);
        }

        public Book DeleteBook(int bookId)
        {
            return _bookRepository.DeleteBook(bookId);
        }

        public Book GetBookById(int bookId)
        {
            return _bookRepository.GetBookById(bookId);
        }

        public ICollection<Book> GetAllBooks()
        {
            return _bookRepository.GetAllBooks();
        }

        public ICollection<Book> GetBooksByCategory(int categoryId)
        {
            return _bookRepository.GetBooksByCategory(categoryId);
        }

        public ICollection<Book> SearchBooks(string searchTerm)
        {
            return _bookRepository.SearchBooks(searchTerm);
        }

        public ICollection<Book> GetMostBorrowedBooks(int top = 5)
        {
            return _bookRepository.GetMostBorrowedBooks(top);
        }

        public void AddBookWithCopies(string title, string author, int categoryId, int copyCount)
        {
            var category = _context.BookCategories.Find(categoryId);
            if (category == null)
            {
                throw new CategoryNotFoundException($"Category ID {categoryId} does not exist.");
            }

            _context.Database.ExecuteSqlInterpolated(
                $@"SELECT add_book_with_copies({title}, {author}, {categoryId}, {copyCount})"
            );
        }

        public bool UpdateBookCopyStatus(int copyId, LibManageModelLibrary.Enums.BookCopyStatus status)
        {
            var copy = _bookCopyRepository.GetBookCopyById(copyId);
            if (copy == null) return false;

            copy.Status = status;
            _bookCopyRepository.UpdateBookCopy(copy);
            return true;
        }

        public ICollection<BookCategory> GetAllCategories()
        {
            return _context.BookCategories.OrderBy(c => c.CategoryId).ToList();
        }
    }
}