using LibManageBLLibrary.Services;
using LibManageFEApplication.Helpers;
using LibManageModelLibrary.Enums;

namespace LibManageFEApplication.Menus
{
    public class FineManagementMenu
    {
        private readonly FinePaymentService _finePaymentService;
        private readonly MemberService _memberService;
        private readonly BorrowingService _borrowingService;
        private readonly ReportService _reportService;

        public FineManagementMenu()
        {
            _finePaymentService = new FinePaymentService();
            _memberService = new MemberService();
            _borrowingService = new BorrowingService();
            _reportService = new ReportService();
        }

        public void ShowMenu()
        {
            bool back = false;

            while (!back)
            {
                ConsoleHelper.PrintHeading("\n===== FINE MANAGEMENT =====");
                Console.WriteLine("1. View Pending Fines");
                Console.WriteLine("2. Pay Fine");
                Console.WriteLine("3. View Fine History");
                Console.WriteLine("4. Back");
                Console.Write("\nEnter choice : ");

                try
                {
                    int choice = int.Parse(Console.ReadLine() ?? "0");

                    switch (choice)
                    {
                        case 1:
                            ViewPendingFines();
                            break;
                        case 2:
                            PayFine();
                            break;
                        case 3:
                            ViewFineHistory();
                            break;
                        case 4:
                            back = true;
                            break;
                        default:
                            ConsoleHelper.PrintError("Invalid Choice");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    ConsoleHelper.PrintError($"Error: {ex.Message}");
                }
            }
        }

        private void ListMembers()
        {
            Console.WriteLine("\nAll Members:");
            var members = _memberService.GetAllMembers();
            foreach (var member in members)
            {
                Console.WriteLine($"ID: {member.MemberId} | Name: {member.Member_Name} | Phone: {member.Member_Phone}");
            }
        }

        private bool ListMembersWithPendingFines()
        {
            Console.WriteLine("\nMembers With Pending Fines:");
            var members = _reportService.GetMembersWithPendingFines();
            if (members.Count == 0)
            {
                Console.WriteLine("None.");
                return false;
            }
            foreach (var member in members)
            {
                var fines = _finePaymentService.GetPendingFines(member.MemberId);
                decimal totalFine = fines.Sum(f => f.AmountPaid);
                Console.WriteLine($"ID: {member.MemberId} | Name: {member.Member_Name} | Total Fine: ₹{totalFine}");
            }
            return true;
        }

        private void ViewPendingFines()
        {
            try
            {
                int memberId;
                if (CurrentSession.LoggedInUser.Role == UserRole.Admin)
                {
                    if (!ListMembersWithPendingFines()) return;
                    Console.Write("\nEnter Member ID: ");
                    memberId = int.Parse(Console.ReadLine() ?? "0");
                }
                else
                {
                    memberId = CurrentSession.LoggedInUser.MemberId.Value;
                }

                var member = _memberService.GetMemberById(memberId);
                if (member == null)
                {
                    ConsoleHelper.PrintError("Member not found.");
                    return;
                }

                var fines = _finePaymentService.GetPendingFines(memberId);
                decimal total = _finePaymentService.GetTotalPendingFine(memberId);

                ConsoleHelper.PrintHeading($"\n===== PENDING FINES FOR {member.Member_Name} =====");
                Console.WriteLine($"Total Pending: ₹{total}\n");

                if (fines.Count == 0)
                {
                    Console.WriteLine("No pending fines.");
                    return;
                }

                foreach (var fine in fines)
                {
                    Console.WriteLine($"Fine ID: {fine.PaymentId}");
                    Console.WriteLine($"Amount: ₹{fine.AmountPaid}");
                    Console.WriteLine($"Type: {fine.FineType}");
                    Console.WriteLine($"Created: {fine.CreatedDate:yyyy-MM-dd}");
                    if (!string.IsNullOrEmpty(fine.Notes))
                        Console.WriteLine($"Notes: {fine.Notes}");
                    Console.WriteLine("---");
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Error: {ex.Message}");
            }
        }

        private void PayFine()
        {
            try
            {
                int memberId;
                if (CurrentSession.LoggedInUser.Role == UserRole.Admin)
                {
                    if (!ListMembersWithPendingFines()) return;
                    Console.Write("\nEnter Member ID: ");
                    memberId = int.Parse(Console.ReadLine() ?? "0");
                }
                else
                {
                    memberId = CurrentSession.LoggedInUser.MemberId.Value;
                }

                var member = _memberService.GetMemberById(memberId);
                if (member == null)
                {
                    ConsoleHelper.PrintError("Member not found.");
                    return;
                }

                var pendingFines = _finePaymentService.GetPendingFines(memberId);
                if (pendingFines.Count == 0)
                {
                    Console.WriteLine("No pending fines to pay.");
                    return;
                }

                ConsoleHelper.PrintHeading($"\n===== PENDING FINES FOR {member.Member_Name} =====");
                foreach (var f in pendingFines)
                {
                    Console.WriteLine($"Fine ID: {f.PaymentId} | Amount: ₹{f.AmountPaid} | Type: {f.FineType}");
                }

                Console.Write("\nEnter Fine ID: ");
                int fineId = int.Parse(Console.ReadLine() ?? "0");

                var fine = _finePaymentService.GetFineById(fineId);
                if (fine == null)
                {
                    ConsoleHelper.PrintError("Fine not found.");
                    return;
                }

                Console.WriteLine($"Fine Amount: ₹{fine.AmountPaid}");
                Console.Write("Enter Amount To Pay: ");
                decimal amount = decimal.Parse(Console.ReadLine() ?? "0");

                if (_finePaymentService.PayFine(fineId, amount))
                {
                    ConsoleHelper.PrintSuccess("Fine paid successfully!");
                }
                else
                {
                    ConsoleHelper.PrintError("Failed to pay fine.");
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Error: {ex.Message}");
            }
        }

        private void ViewFineHistory()
        {
            try
            {
                int memberId;
                if (CurrentSession.LoggedInUser.Role == UserRole.Admin)
                {
                    ListMembers();
                    Console.Write("\nEnter Member ID: ");
                    memberId = int.Parse(Console.ReadLine() ?? "0");
                }
                else
                {
                    memberId = CurrentSession.LoggedInUser.MemberId.Value;
                }

                var member = _memberService.GetMemberById(memberId);
                if (member == null)
                {
                    ConsoleHelper.PrintError("Member not found.");
                    return;
                }

                var history = _finePaymentService.GetFineHistory(memberId);

                ConsoleHelper.PrintHeading($"\n===== FINE HISTORY FOR {member.Member_Name} =====\n");

                if (history.Count == 0)
                {
                    Console.WriteLine("No fine history.");
                    return;
                }

                foreach (var fine in history)
                {
                    Console.WriteLine($"Fine ID: {fine.PaymentId}");
                    Console.WriteLine($"Amount: ₹{fine.AmountPaid}");
                    Console.WriteLine($"Type: {fine.FineType}");
                    Console.WriteLine($"Status: {fine.PaidStatus}");
                    Console.WriteLine($"Created: {fine.CreatedDate:yyyy-MM-dd}");
                    if (fine.PaidDate.HasValue)
                        Console.WriteLine($"Paid: {fine.PaidDate:yyyy-MM-dd}");
                    if (!string.IsNullOrEmpty(fine.Notes))
                        Console.WriteLine($"Notes: {fine.Notes}");
                    Console.WriteLine("---");
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Error: {ex.Message}");
            }
        }
    }
}