using LibManageFEApplication.Misc;

using LibManageFEApplication.Helpers;

namespace LibManageFEApplication.Menus
{
    public class AdminMenu
    {
        public void ShowMenu()
        {
            bool exit = false;

            while (!exit)
            {
                ConsoleHelper.PrintHeading("\n===== LIBRARY MANAGEMENT =====");

                Console.WriteLine("1. Member Management");
                Console.WriteLine("2. Book Management");
                Console.WriteLine("3. Borrow Book");
                Console.WriteLine("4. Return Book");
                Console.WriteLine("5. Fine Management");
                Console.WriteLine("6. Reports");
                Console.WriteLine("7. Exit");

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
                            new MemberManagementMenu().ShowMenu();
                            break;

                        case 2:
                            new BookManagementMenu().ShowMenu();
                            break;

                        case 3:
                            new BorrowBookMenu().ShowMenu();
                            break;

                        case 4:
                            new ReturnBookMenu().ShowMenu();
                            break;

                        case 5:
                            new FineManagementMenu().ShowMenu();
                            break;

                        case 6:
                            new ReportsMenu().ShowMenu();
                            break;

                        case 7:
                            exit = true;
                            break;

                        default:
                            ConsoleHelper.PrintError("Invalid Choice");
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
    }
}
