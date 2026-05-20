using LibraryManagement.Models;

namespace LibraryManagement.Repositories
{
    public interface IBookRepository
    {
        Book AddBook(Book book);

        ICollection<Book> GetAllBooks();

        Book? GetBookById(int id);

        ICollection<Book> SearchBooks(string title);
    }
}