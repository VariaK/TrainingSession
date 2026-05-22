using LibManageBLLibrary.Services;
using LibManageModelLibrary.Enums;
using LibManageFEApplication.Helpers;

namespace LibManageFEApplication.Menus
{
    public class ReportsMenu
    {
        private readonly BorrowingService _borrowingService;
        private readonly BookService _bookService;
        private readonly MemberService _memberService;
        private readonly FinePaymentService _finePaymentService;
        private readonly ReportService _reportService;

        public ReportsMenu()
        {
            _borrowingService = new BorrowingService();
            _bookService = new BookService();
            _memberService = new MemberService();
            _finePaymentService = new FinePaymentService();
            _reportService = new ReportService();
        }

        public void ShowMenu()
        {
            bool back = false;
            bool isAdmin = CurrentSession.LoggedInUser.Role == UserRole.Admin;

            while (!back)
            {
                ConsoleHelper.PrintHeading("\n===== REPORTS =====");
                if (isAdmin)
                {
                    Console.WriteLine("1. Books Currently Borrowed");
                    Console.WriteLine("2. Overdue Books");
                    Console.WriteLine("3. Members With Pending Fines");
                    Console.WriteLine("4. Most Borrowed Books");
                    Console.WriteLine("5. Available Books By Category");
                    Console.WriteLine("6. Member Borrowing History");
                    Console.WriteLine("7. Back");
                }
                else
                {
                    Console.WriteLine("1. Most Borrowed Books");
                    Console.WriteLine("2. My Pending Fines");
                    Console.WriteLine("3. Back");
                }
                Console.Write("\nEnter choice : ");

                try
                {
                    int choice = int.Parse(Console.ReadLine() ?? "0");

                    if (!isAdmin)
                    {
                        if (choice == 1) choice = 4;
                        else if (choice == 2) choice = 8;
                        else if (choice == 3) choice = 7;
                        else choice = 0; // Trigger Invalid Choice
                    }

                    switch (choice)
                    {
                        case 1:
                            ViewBorrowedBooks();
                            break;
                        case 2:
                            ViewOverdueBooks();
                            break;
                        case 3:
                            ViewMembersWithPendingFines();
                            break;
                        case 4:
                            ViewMostBorrowedBooks();
                            break;
                        case 5:
                            ViewAvailableBooksByCategory();
                            break;
                        case 6:
                            ViewMemberBorrowingHistory();
                            break;
                        case 7:
                            back = true;
                            break;
                        case 8:
                            ViewMyPendingFines();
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

        private void ListCategories()
        {
            Console.WriteLine("\nAvailable Categories:");
            var categories = _bookService.GetAllCategories();
            foreach (var category in categories)
            {
                Console.WriteLine($"{category.CategoryId}. {category.Category_Name}");
            }
        }

        private void ViewBorrowedBooks()
        {
            try
            {
                var borrowings = _reportService.GetBorrowedBooks();

                ConsoleHelper.PrintHeading("\n===== BOOKS CURRENTLY BORROWED =====");
                Console.WriteLine($"Total Borrowed: {borrowings.Count}\n");

                if (borrowings.Count == 0)
                {
                    Console.WriteLine("No books currently borrowed.");
                    return;
                }

                foreach (var borrowing in borrowings)
                {
                    Console.WriteLine($"ID: {borrowing.BorrowingId}");
                    Console.WriteLine($"Member: {borrowing.Member?.Member_Name}");
                    Console.WriteLine($"Book: {borrowing.BookCopy?.Book?.Title}");
                    Console.WriteLine($"Borrowed: {borrowing.BorrowDate:yyyy-MM-dd}");
                    Console.WriteLine($"Due: {borrowing.DueDate:yyyy-MM-dd}");
                    Console.WriteLine("---");
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Error: {ex.Message}");
            }
        }

        private void ViewOverdueBooks()
        {
            try
            {
                var overdueBooks = _reportService.GetOverdueBooks();

                ConsoleHelper.PrintHeading("\n===== OVERDUE BOOKS =====");
                Console.WriteLine($"Total Overdue: {overdueBooks.Count}\n");

                if (overdueBooks.Count == 0)
                {
                    Console.WriteLine("No overdue books.");
                    return;
                }

                foreach (var borrowing in overdueBooks)
                {
                    int delayedDays = (DateTime.UtcNow - borrowing.DueDate).Days;
                    decimal fine = _finePaymentService.CalculatePotentialFine(borrowing);

                    Console.WriteLine($"ID: {borrowing.BorrowingId}");
                    Console.WriteLine($"Member: {borrowing.Member?.Member_Name}");
                    Console.WriteLine($"Book: {borrowing.BookCopy?.Book?.Title}");
                    Console.WriteLine($"Delayed By: {delayedDays} days");
                    Console.WriteLine($"Fine: ₹{fine}");
                    Console.WriteLine("---");
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Error: {ex.Message}");
            }
        }

        private void ViewMembersWithPendingFines()
        {
            try
            {
                var members = _reportService.GetMembersWithPendingFines();

                ConsoleHelper.PrintHeading("\n===== MEMBERS WITH PENDING FINES =====");
                Console.WriteLine($"Total Members: {members.Count}\n");

                if (members.Count == 0)
                {
                    Console.WriteLine("No members with pending fines.");
                    return;
                }

                foreach (var member in members)
                {
                    var fines = _finePaymentService.GetPendingFines(member.MemberId);
                    decimal totalFine = fines.Sum(f => f.AmountPaid);

                    Console.WriteLine($"ID: {member.MemberId}");
                    Console.WriteLine($"Name: {member.Member_Name}");
                    Console.WriteLine($"Email: {member.Member_Email}");
                    Console.WriteLine($"Phone: {member.Member_Phone}");
                    Console.WriteLine($"Total Pending Fine: ₹{totalFine}");
                    Console.WriteLine($"Fine Count: {fines.Count}");
                    Console.WriteLine("---");
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Error: {ex.Message}");
            }
        }

        private void ViewMyPendingFines()
        {
            try
            {
                int memberId = CurrentSession.LoggedInUser.MemberId.Value;
                var fines = _finePaymentService.GetPendingFines(memberId);
                decimal totalFine = fines.Sum(f => f.AmountPaid);

                ConsoleHelper.PrintHeading($"\n===== MY PENDING FINES =====");
                Console.WriteLine($"Total Pending Fine: ₹{totalFine}\n");

                if (fines.Count == 0)
                {
                    Console.WriteLine("You have no pending fines.");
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

        private void ViewMostBorrowedBooks()
        {
            try
            {
                int top = 5;

                var books = _reportService.GetMostBorrowedBooks(top);

                ConsoleHelper.PrintHeading($"\n===== TOP {top} MOST BORROWED BOOKS =====\n");

                if (books.Count == 0)
                {
                    Console.WriteLine("No books found.");
                    return;
                }

                int rank = 1;
                foreach (var book in books)
                {
                    int borrowCount = book.BookCopies?.Sum(bc => bc.Borrowings?.Count ?? 0) ?? 0;
                    Console.WriteLine($"{rank}. {book.Title}");
                    Console.WriteLine($"   Author: {book.Author}");
                    Console.WriteLine($"   Times Borrowed: {borrowCount}");
                    Console.WriteLine("   ---");
                    rank++;
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Error: {ex.Message}");
            }
        }

        private void ViewAvailableBooksByCategory()
        {
            try
            {
                ListCategories();
                Console.Write("\nEnter Category ID: ");
                int categoryId = int.Parse(Console.ReadLine() ?? "0");

                var books = _reportService.GetAvailableBooksByCategory(categoryId);

                ConsoleHelper.PrintHeading($"\n===== AVAILABLE BOOKS IN CATEGORY {categoryId} =====\n");

                if (books.Count == 0)
                {
                    Console.WriteLine("No available books in this category.");
                    return;
                }

                foreach (var book in books)
                {
                    int availableCopies = book.BookCopies?.Count(bc => bc.Status == BookCopyStatus.Available) ?? 0;
                    Console.WriteLine($"ID: {book.BookId}");
                    Console.WriteLine($"Title: {book.Title}");
                    Console.WriteLine($"Author: {book.Author}");
                    Console.WriteLine($"Available Copies: {availableCopies}");
                    Console.WriteLine("---");
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError($"Error: {ex.Message}");
            }
        }

        private void ViewMemberBorrowingHistory()
        {
            try
            {
                ListMembers();
                Console.Write("\nEnter Member ID: ");
                int memberId = int.Parse(Console.ReadLine() ?? "0");

                var member = _memberService.GetMemberById(memberId);
                if (member == null)
                {
                    ConsoleHelper.PrintError("Member not found.");
                    return;
                }

                var history = _reportService.GetMemberBorrowingHistory(memberId);

                ConsoleHelper.PrintHeading($"\n===== BORROWING HISTORY FOR {member.Member_Name} =====\n");

                if (history.Count == 0)
                {
                    Console.WriteLine("No borrowing history.");
                    return;
                }

                foreach (var borrowing in history)
                {
                    Console.WriteLine($"Borrowing ID: {borrowing.BorrowingId}");
                    Console.WriteLine($"Book: {borrowing.BookCopy?.Book?.Title}");
                    Console.WriteLine($"Borrow Date: {borrowing.BorrowDate:yyyy-MM-dd}");
                    Console.WriteLine($"Due Date: {borrowing.DueDate:yyyy-MM-dd}");
                    Console.WriteLine($"Return Date: {(borrowing.ReturnDate?.ToString("yyyy-MM-dd") ?? "Not Returned")}");
                    Console.WriteLine($"Status: {borrowing.Status}");
                    if (borrowing.FineAmount > 0)
                        Console.WriteLine($"Fine: ₹{borrowing.FineAmount}");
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