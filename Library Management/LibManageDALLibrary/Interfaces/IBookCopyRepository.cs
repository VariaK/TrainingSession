using LibManageModelLibrary.Models;

namespace LibManageDALLibrary.Interfaces
{
    public interface IBookCopyRepository
    {
        BookCopy AddBookCopy(BookCopy copy);
        BookCopy UpdateBookCopy(BookCopy copy);
        BookCopy GetBookCopyById(int copyId);
        BookCopy GetAvailableCopyByBookId(int bookId);
        ICollection<BookCopy> GetAllBookCopies();
    }
}