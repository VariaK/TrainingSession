using LibManageModelLibrary.Models;

namespace LibManageBLLibrary.Interfaces
{
    public interface IBorrowingService
    {
        Borrowing BorrowBook(int memberId, int bookId);
        Borrowing UpdateBorrowing(Borrowing borrowing);
        Borrowing ReturnBook(int borrowingId);

        ICollection<Borrowing> GetAllBorrowings();

        ICollection<Borrowing> GetBorrowingsByMemberId(int memberId);
    }
}