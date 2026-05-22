using LibManageBLLibrary.Services;
using LibManageFEApplication.Helpers;
using LibManageModelLibrary.Enums;
using System.Linq;

namespace LibManageFEApplication.Menus
{
    public class ReturnBookMenu
    {
        private readonly BorrowingService _borrowingService;
        private readonly MemberService _memberService;
        private readonly ReportService _reportService;

        public ReturnBookMenu()
        {
            _borrowingService = new BorrowingService();
            _memberService = new MemberService();
            _reportService = new ReportService();
        }

        public void ShowMenu()
        {
            try
            {
                ConsoleHelper.PrintHeading("\n===== RETURN BOOK =====");

                int memberId;
                if (CurrentSession.LoggedInUser.Role == UserRole.Admin)
                {
                    Console.WriteLine("\nAll Members:");
                    var members = _memberService.GetAllMembers();
                    foreach (var member in members)
                    {
                        Console.WriteLine($"ID: {member.MemberId} | Name: {member.Member_Name} | Phone: {member.Member_Phone}");
                    }

                    Console.Write("\nEnter Member Id : ");
                    if (!int.TryParse(Console.ReadLine(), out memberId))
                        throw new Exception("Invalid Member Id format.");
                }
                else
                {
                    memberId = CurrentSession.LoggedInUser.MemberId.Value;
                }

                var borrowings = _reportService.GetBorrowedBooksByMember(memberId);
                
                if (borrowings == null || borrowings.Count == 0)
                {
                    Console.WriteLine("\nNo active borrowings found for this member.");
                    return;
                }

                Console.WriteLine("\nActive Borrowings:");
                foreach (var b in borrowings)
                {
                    Console.WriteLine($"Borrowing ID: {b.BorrowingId} | Book: {b.BookCopy?.Book?.Title} | Due Date: {b.DueDate:yyyy-MM-dd}");
                }

                Console.Write("\nEnter Borrowing Id to return : ");
                if (!int.TryParse(Console.ReadLine(), out int borrowingId))
                    throw new Exception("Invalid Borrowing Id format.");

                var borrowing = _borrowingService.ReturnBook(borrowingId);

                ConsoleHelper.PrintSuccess($"\nBook Returned Successfully\n" +
                    $"Fine Amount : ₹{borrowing.FineAmount}"
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nERROR : {ex.Message}");
            }
        }
    }
}