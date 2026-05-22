using LibManageBLLibrary.Services;
using LibManageFEApplication.Helpers;
using LibManageModelLibrary.Enums;

namespace LibManageFEApplication.Menus
{
    public class BorrowBookMenu
    {
        private readonly BorrowingService _borrowingService;
        private readonly BookService _bookService;
        private readonly ReportService _reportService;

        public BorrowBookMenu()
        {
            _borrowingService = new BorrowingService();
            _bookService = new BookService();
            _reportService = new ReportService();
        }

        public void ShowMenu()
        {
            try
            {
                ConsoleHelper.PrintHeading("\n===== BORROW BOOK =====");

                int memberId;
                if (CurrentSession.LoggedInUser.Role == UserRole.Admin)
                {
                    Console.Write("Member Id : ");
                    if (!int.TryParse(Console.ReadLine(), out memberId))
                        throw new Exception("Invalid Member Id format.");
                }
                else
                {
                    memberId = CurrentSession.LoggedInUser.MemberId.Value;
                }

                Console.WriteLine("\nAvailable Categories:");
                var categories = _bookService.GetAllCategories();
                foreach (var category in categories)
                {
                    Console.WriteLine($"{category.CategoryId}. {category.Category_Name}");
                }

                Console.Write("\nEnter Category Id : ");
                if (!int.TryParse(Console.ReadLine(), out int categoryId))
                    throw new Exception("Invalid Category Id format.");

                var books = _reportService.GetAvailableBooksByCategory(categoryId);
                if (books.Count == 0)
                {
                    Console.WriteLine("\nNo books currently available in this category.");
                    return;
                }

                ConsoleHelper.PrintHeading($"\n===== AVAILABLE BOOKS IN CATEGORY {categoryId} =====");
                foreach (var book in books)
                {
                    int availableCopies = book.BookCopies?.Count(bc => bc.Status == BookCopyStatus.Available) ?? 0;
                    Console.WriteLine($"Book ID: {book.BookId} | Title: {book.Title} | Author: {book.Author} | Available Copies: {availableCopies}");
                }

                Console.Write("\nEnter Book Id to Borrow : ");
                if (!int.TryParse(Console.ReadLine(), out int bookId))
                    throw new Exception("Invalid Book Id format.");

                var borrowing = _borrowingService.BorrowBook(memberId, bookId);

                ConsoleHelper.PrintSuccess($"\nBook Borrowed Successfully\n" +
                    $"Borrowing Id : {borrowing.BorrowingId}\n" +
                    $"Due Date : {borrowing.DueDate:yyyy-MM-dd}"
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nERROR : {ex.Message}");
            }
        }
    }
}