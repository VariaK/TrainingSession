using LibManageBLLibrary.Services;
using LibManageModelLibrary.Enums;
using LibManageModelLibrary.Models;
using LibManageFEApplication.Helpers;
using LibManageFEApplication.Misc;

namespace LibManageFEApplication.Menus
{
    public class LoginMenu
    {
        private readonly UserService _userService;
        private readonly MemberService _memberService;

        public LoginMenu()
        {
            _userService = new UserService();
            _memberService = new MemberService();
        }

        public void ShowMenu()
        {
            bool exit = false;

            while (!exit)
            {
                ConsoleHelper.PrintHeading("\n===== LIBRARY LOGIN =====");

                Console.WriteLine("1. Login");
                Console.WriteLine("2. Register");
                Console.WriteLine("3. Exit");

                Console.Write("\nEnter choice : ");

                try
                {
                    if (!int.TryParse(Console.ReadLine(), out int choice))
                    {
                        throw new InvalidMenuChoiceException();
                    }

                    switch (choice)
                    {
                        case 1:
                            Login();
                            break;

                        case 2:
                            Register();
                            break;

                        case 3:
                            exit = true;
                            break;
                    }
                }
                catch (InvalidMenuChoiceException ex)
                {
                    ConsoleHelper.PrintError($"\nError: {ex.Message}");
                }
                catch (Exception ex)
                {
                    ConsoleHelper.PrintError($"\nUnexpected Error: {ex.Message}");
                }
            }
        }

        private void Login()
        {
            Console.Write("Username : ");
            string username = Console.ReadLine();

            Console.Write("Password : ");
            string password = Console.ReadLine();

            User user;
            try
            {
                user = _userService.Login(
                        username,
                        password
                    );
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"\nLogin failed: {ex.Message}");
                return;
            }

            CurrentSession.LoggedInUser = user;

            ConsoleHelper.PrintSuccess($"\nWelcome {user.Username}");

            if (user.Role == UserRole.Admin)
            {
                new AdminMenu().ShowMenu();
            }
            else
            {
                new MemberMenu().ShowMenu();
            }
        }

        private void Register()
        {
            try
            {
                Console.Write("Name : ");
                string name = Console.ReadLine();

                Console.Write("Email : ");
                string email = Console.ReadLine();

                Console.Write("Phone : ");
                string phone = Console.ReadLine();

                Console.WriteLine("\nMembership Types:");
                Console.WriteLine("1. Basic");
                Console.WriteLine("2. Student");
                Console.WriteLine("3. Premium");
                Console.Write("Select Membership Type (1-3): ");
                int membershipTypeId = int.TryParse(Console.ReadLine(), out int mId) ? mId : 1;

                Console.Write("Username : ");
                string username = Console.ReadLine();

                Console.Write("Password : ");
                string password = Console.ReadLine();

                var member = new Member()
                {
                    Member_Name = name,
                    Member_Email = email,
                    Member_Phone = phone,
                    MembershipTypeId = membershipTypeId,
                    IsActive = true,
                    JoinDate = DateTime.UtcNow
                };

                var addedMember = _memberService.AddMember(member);

                var user = new User()
                {
                    Username = username,
                    Password = password,
                    Role = UserRole.Member,
                    MemberId = addedMember.MemberId
                };

                _userService.Register(user);

                ConsoleHelper.PrintSuccess("\nRegistration Successful");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"\nRegistration Failed: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Details: {ex.InnerException.Message}");
                }
            }
        }
    }
}