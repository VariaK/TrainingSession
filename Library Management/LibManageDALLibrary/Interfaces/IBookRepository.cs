using LibManageModelLibrary.Models;

namespace LibManageDALLibrary.Interfaces
{
    public interface IBookRepository
    {
        Book AddBook(Book book);
        Book UpdateBook(Book book);
        Book DeleteBook(int bookId);
        Book GetBookById(int bookId);
        ICollection<Book> GetAllBooks();
        ICollection<Book> GetBooksByCategory(int categoryId);
        ICollection<Book> SearchBooks(string searchTerm);
        ICollection<Book> GetMostBorrowedBooks(int top = 5);
    }
}