using LibManageBLLibrary.Services;
using LibManageFEApplication.Helpers;
namespace LibManageFEApplication.Menus
{
    public class MemberMenu
    {
        public void ShowMenu()
        {
            bool exit = false;

            while (!exit)
            {
                ConsoleHelper.PrintHeading("\n===== MEMBER MENU =====");

                Console.WriteLine("1. View Books");
                Console.WriteLine("2. Borrow Book");
                Console.WriteLine("3. Return Book");
                Console.WriteLine("4. View My Borrowings");
                Console.WriteLine("5. View My Profile");
                Console.WriteLine("6. Reports");
                Console.WriteLine("7. Fine Management");
                Console.WriteLine("8. Logout");

                Console.Write("\nEnter choice : ");

                try
                {
                    if (!int.TryParse(Console.ReadLine(), out int choice))
                    {
                        ConsoleHelper.PrintError("Invalid input. Please enter a number.");
                        continue;
                    }

                    switch (choice)
                    {
                        case 1:
                            new BookManagementMenu()
                                .ViewBooks();
                            break;

                        case 2:
                            new BorrowBookMenu()
                                .ShowMenu();
                            break;

                        case 3:
                            new ReturnBookMenu()
                                .ShowMenu();
                            break;

                        case 4:
                            ViewMyBorrowings();
                            break;

                        case 5:
                            ViewMyProfile();
                            break;

                        case 6:
                            new ReportsMenu().ShowMenu();
                            break;

                        case 7:
                            new FineManagementMenu().ShowMenu();
                            break;

                        case 8:
                            exit = true;
                            break;
                    }
                }
                catch (Exception ex)
                {
                    ConsoleHelper.PrintError($"\nError: {ex.Message}");
                }
            }
        }

        private void ViewMyProfile()
        {
            try
            {
                int memberId = CurrentSession.LoggedInUser.MemberId.Value;
                var memberService = new MemberService();
                var member = memberService.GetMemberById(memberId);

                if (member == null)
                {
                    ConsoleHelper.PrintError("Member profile not found.");
                    return;
                }

                string status = member.IsActive ? "Active" : "Inactive";
                ConsoleHelper.PrintHeading("\n===== MY PROFILE =====");
                Console.WriteLine($"ID: {member.MemberId}");
                Console.WriteLine($"Name: {member.Member_Name}");
                Console.WriteLine($"Email: {member.Member_Email}");
                Console.WriteLine($"Phone: {member.Member_Phone}");
                Console.WriteLine($"Type: {member.MembershipType?.Membership_Name}");
                Console.WriteLine($"Status: {status}");
                Console.WriteLine($"Joined: {member.JoinDate:yyyy-MM-dd}");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"\nError: {ex.Message}");
            }
        }
        private void ViewMyBorrowings()
        {
            BorrowingService borrowingService =
                new BorrowingService();

            int memberId =
                CurrentSession
                .LoggedInUser
                .MemberId
                .Value;

            var borrowings =
                borrowingService
                .GetBorrowingsByMemberId(memberId);

            ConsoleHelper.PrintHeading("\n===== MY BORROWINGS =====");

            foreach (var borrowing in borrowings)
            {
                Console.WriteLine(
                    $"{borrowing.BorrowingId} | " +
                    $"{borrowing.BookCopy.Book.Title} | " +
                    $"{borrowing.Status} | " +
                    $"Due : {borrowing.DueDate}"
                );
            }
        }
    }
}