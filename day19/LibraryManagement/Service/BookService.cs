using LibraryManagement.Models;
using LibraryManagement.Repositories;

namespace LibraryManagement.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repository;

        public BookService(IBookRepository repository)
        {
            _repository = repository;
        }

        public Book AddBook(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title))
                throw new Exception("Book title cannot be empty");

            if (string.IsNullOrWhiteSpace(book.Author))
                throw new Exception("Author name cannot be empty");

            if (book.AvailableCopies < 0)
                throw new Exception("Available copies cannot be negative");

            return _repository.AddBook(book);
        }

        public ICollection<Book> GetAllBooks()
        {
            return _repository.GetAllBooks();
        }

        public Book? GetBookById(int id)
        {
            return _repository.GetBookById(id);
        }

        public ICollection<Book> SearchBooks(string title)
        {
            return _repository.SearchBooks(title);
        }
    }
}