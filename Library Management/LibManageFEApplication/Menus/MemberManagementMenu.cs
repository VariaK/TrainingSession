using LibManageBLLibrary.Services;
using LibManageModelLibrary.Models;

using LibManageFEApplication.Helpers;

namespace LibManageFEApplication.Menus
{
    public class MemberManagementMenu
    {
        private readonly MemberService _memberService;

        public MemberManagementMenu()
        {
            _memberService = new MemberService();
        }

        public void ShowMenu()
        {
            bool back = false;

            while (!back)
            {
                ConsoleHelper.PrintHeading("\n===== MEMBER MANAGEMENT =====");
                Console.WriteLine("1. Add Member");
                Console.WriteLine("2. View All Members");
                Console.WriteLine("3. Search by Phone");
                Console.WriteLine("4. Search by Email");
                Console.WriteLine("5. Update Membership Status");
                Console.WriteLine("6. Deactivate Member");
                Console.WriteLine("7. Back");
                Console.Write("\nEnter choice : ");

                try
                {
                    int choice = int.Parse(Console.ReadLine() ?? "0");

                    switch (choice)
                    {
                        case 1:
                            AddMember();
                            break;
                        case 2:
                            ViewMembers();
                            break;
                        case 3:
                            SearchByPhone();
                            break;
                        case 4:
                            SearchByEmail();
                            break;
                        case 5:
                            UpdateMembershipStatus();
                            break;
                        case 6:
                            DeactivateMember();
                            break;
                        case 7:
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

        private void AddMember()
        {
            try
            {
                Console.Write("Name : ");
                string name = Console.ReadLine() ?? "";

                Console.Write("Email : ");
                string email = Console.ReadLine() ?? "";

                Console.Write("Phone : ");
                string phone = Console.ReadLine() ?? "";

                Console.WriteLine("\nMembership Types:");
                Console.WriteLine("1. Basic");
                Console.WriteLine("2. Student");
                Console.WriteLine("3. Premium");
                Console.Write("Select Membership Type (1-3): ");
                int membershipTypeId = int.Parse(Console.ReadLine() ?? "1");

                var member = new Member()
                {
                    Member_Name = name,
                    Member_Email = email,
                    Member_Phone = phone,
                    MembershipTypeId = membershipTypeId,
                    IsActive = true,
                    JoinDate = DateTime.UtcNow
                };

                _memberService.AddMember(member);
                ConsoleHelper.PrintSuccess("\nMember Added Successfully");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Error: {ex.Message}");
            }
        }

        private void ViewMembers()
        {
            try
            {
                var members = _memberService.GetAllMembers();

                ConsoleHelper.PrintHeading("\n===== ALL MEMBERS =====\n");
                if (members.Count == 0)
                {
                    Console.WriteLine("No members found.");
                    return;
                }

                foreach (var member in members)
                {
                    string status = member.IsActive ? "Active" : "Inactive";
                    Console.WriteLine($"ID: {member.MemberId}");
                    Console.WriteLine($"Name: {member.Member_Name}");
                    Console.WriteLine($"Email: {member.Member_Email}");
                    Console.WriteLine($"Phone: {member.Member_Phone}");
                    Console.WriteLine($"Type: {member.MembershipType?.Membership_Name}");
                    Console.WriteLine($"Status: {status}");
                    Console.WriteLine($"Joined: {member.JoinDate:yyyy-MM-dd}");
                    Console.WriteLine("---");
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Error: {ex.Message}");
            }
        }

        private void SearchByPhone()
        {
            try
            {
                Console.Write("Enter Phone Number: ");
                string phone = Console.ReadLine() ?? "";

                var member = _memberService.SearchByPhone(phone);
                if (member == null)
                {
                    ConsoleHelper.PrintError("Member not found.");
                    return;
                }

                DisplayMember(member);
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Error: {ex.Message}");
            }
        }

        private void SearchByEmail()
        {
            try
            {
                Console.Write("Enter Email: ");
                string email = Console.ReadLine() ?? "";

                var member = _memberService.SearchByEmail(email);
                if (member == null)
                {
                    ConsoleHelper.PrintError("Member not found.");
                    return;
                }

                DisplayMember(member);
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Error: {ex.Message}");
            }
        }

        private void UpdateMembershipStatus()
        {
            try
            {
                ViewMembers();
                Console.Write("\nEnter Member ID: ");
                int memberId = int.Parse(Console.ReadLine() ?? "0");

                var member = _memberService.GetMemberById(memberId);
                if (member == null)
                {
                    ConsoleHelper.PrintError("Member not found.");
                    return;
                }

                Console.WriteLine($"Current Status: {(member.IsActive ? "Active" : "Inactive")}");
                Console.Write("Activate (Y/N)? ");
                bool activate = Console.ReadLine()?.ToUpper() == "Y";

                if (_memberService.UpdateMembershipStatus(memberId, activate))
                {
                    ConsoleHelper.PrintSuccess("Membership status updated successfully.");
                }
                else
                {
                    ConsoleHelper.PrintError("Failed to update membership status.");
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Error: {ex.Message}");
            }
        }

        private void DeactivateMember()
        {
            try
            {
                ViewMembers();
                Console.Write("\nEnter Member ID: ");
                int memberId = int.Parse(Console.ReadLine() ?? "0");

                if (_memberService.DeactivateMember(memberId))
                {
                    ConsoleHelper.PrintSuccess("Member deactivated successfully.");
                }
                else
                {
                    ConsoleHelper.PrintError("Failed to deactivate member.");
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Error: {ex.Message}");
            }
        }

        private void DisplayMember(Member member)
        {
            string status = member.IsActive ? "Active" : "Inactive";
            ConsoleHelper.PrintHeading("\n===== MEMBER DETAILS =====");
            Console.WriteLine($"ID: {member.MemberId}");
            Console.WriteLine($"Name: {member.Member_Name}");
            Console.WriteLine($"Email: {member.Member_Email}");
            Console.WriteLine($"Phone: {member.Member_Phone}");
            Console.WriteLine($"Type: {member.MembershipType?.Membership_Name}");
            Console.WriteLine($"Status: {status}");
            Console.WriteLine($"Joined: {member.JoinDate:yyyy-MM-dd}");
        }
    }
}