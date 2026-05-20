using LibraryManagement.Models;

namespace LibraryManagement.Services
{
    public interface IBookService
    {
        Book AddBook(Book book);

        ICollection<Book> GetAllBooks();

        Book? GetBookById(int id);

        ICollection<Book> SearchBooks(string title);
    }
}