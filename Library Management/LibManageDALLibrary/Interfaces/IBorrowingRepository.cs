using LibManageModelLibrary.Models;

namespace LibManageDALLibrary.Interfaces
{
    public interface IBorrowingRepository
    {
        Borrowing AddBorrowing(Borrowing borrowing);
        Borrowing UpdateBorrowing(Borrowing borrowing);
        Borrowing GetBorrowingById(int borrowingId);
        ICollection<Borrowing> GetAllBorrowings();
        ICollection<Borrowing> GetBorrowingsByMemberId(int memberId);
        ICollection<Borrowing> GetOverdueBooks();
        ICollection<Borrowing> GetMemberActiveBorrowings(int memberId);
        ICollection<Borrowing> GetMemberBorrowingHistory(int memberId);
        Borrowing GetActiveBorrowingByBookAndMember(int bookId, int memberId);
    }
}