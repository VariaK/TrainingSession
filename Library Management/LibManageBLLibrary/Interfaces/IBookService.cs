using LibManageModelLibrary.Models;

namespace LibManageBLLibrary.Interfaces
{
    public interface IBookService
    {
        Book AddBook(Book book);
        Book UpdateBook(Book book);
        Book DeleteBook(int bookId);
        Book GetBookById(int bookId);
        ICollection<Book> GetAllBooks();
        ICollection<Book> GetBooksByCategory(int categoryId);
        ICollection<Book> SearchBooks(string searchTerm);
        ICollection<Book> GetMostBorrowedBooks(int top = 5);
        void AddBookWithCopies(string title, string author, int categoryId, int copyCount);
        bool UpdateBookCopyStatus(int copyId, LibManageModelLibrary.Enums.BookCopyStatus status);
        ICollection<BookCategory> GetAllCategories();
    }
}