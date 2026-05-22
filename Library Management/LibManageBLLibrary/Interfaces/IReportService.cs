using LibManageModelLibrary.Models;

namespace LibManageBLLibrary.Interfaces
{
    public interface IReportService
    {
        ICollection<Borrowing> GetBorrowedBooks();
        ICollection<Borrowing> GetBorrowedBooksByMember(int memberId);
        ICollection<Borrowing> GetOverdueBooks();
        ICollection<Member> GetMembersWithPendingFines();
        ICollection<Book> GetMostBorrowedBooks(int top = 5);
        ICollection<Book> GetAvailableBooksByCategory(int categoryId);
        ICollection<Borrowing> GetMemberBorrowingHistory(int memberId);
    }
}
