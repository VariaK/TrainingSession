using LibManageBLLibrary.Services;
using LibManageFEApplication.Misc;

using LibManageFEApplication.Helpers;

namespace LibManageFEApplication.Menus
{
    public class BookManagementMenu
    {
        private readonly BookService _bookService;

        public BookManagementMenu()
        {
            _bookService = new BookService();
        }

        public void ShowMenu()
        {
            bool back = false;

            while (!back)
            {
                ConsoleHelper.PrintHeading("\n===== BOOK MANAGEMENT =====");

                Console.WriteLine("1. Add Book");
                Console.WriteLine("2. View Books");
                Console.WriteLine("3. View Available Books");
                Console.WriteLine("4. Search Books");
                Console.WriteLine("5. Mark Copy Damaged/Unavailable");
                Console.WriteLine("6. Back");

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
                            AddBook();
                            break;
                        case 2:
                            ViewBooks();
                            break;
                        case 3:
                            ViewAvailableBooks();
                            break;
                        case 4:
                            SearchBooks();
                            break;
                        case 5:
                            MarkCopyDamaged();
                            break;
                        case 6:
                            back = true;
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

        private void AddBook()
        {
            try
            {
                Console.Write("Title : ");
                string title = Console.ReadLine() ?? "";

                Console.Write("Author : ");
                string author = Console.ReadLine() ?? "";

                Console.WriteLine("\nAvailable Categories:");
                var categories = _bookService.GetAllCategories();
                foreach (var category in categories)
                {
                    Console.WriteLine($"{category.CategoryId}. {category.Category_Name}");
                }

                Console.Write("\nCategory Id : ");
                if (!int.TryParse(Console.ReadLine(), out int categoryId))
                    throw new Exception("Invalid Category Id format.");

                Console.Write("Number Of Copies : ");
                if (!int.TryParse(Console.ReadLine(), out int copyCount))
                    throw new Exception("Invalid Number Of Copies format.");

                _bookService.AddBookWithCopies(
                    title,
                    author,
                    categoryId,
                    copyCount
                );

                ConsoleHelper.PrintSuccess("\nBook Added Successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nERROR : {ex.Message}");
            }
        }

        public void ViewBooks()
        {
            Console.WriteLine("\nAvailable Categories (Enter 0 for All Books):");
            var categories = _bookService.GetAllCategories();
            foreach (var category in categories)
            {
                Console.WriteLine($"{category.CategoryId}. {category.Category_Name}");
            }

            Console.Write("\nEnter Category Id : ");
            if (!int.TryParse(Console.ReadLine(), out int categoryId))
            {
                ConsoleHelper.PrintError("Invalid Category Id format.");
                return;
            }

            ICollection<LibManageModelLibrary.Models.Book> books;
            if (categoryId == 0)
            {
                books = _bookService.GetAllBooks();
            }
            else
            {
                books = _bookService.GetBooksByCategory(categoryId);
            }

            if (books.Count == 0)
            {
                Console.WriteLine("\nNo books found.");
                return;
            }

            ConsoleHelper.PrintHeading($"\n===== BOOKS =====");
            foreach (var book in books)
            {
                Console.WriteLine(
                    $"ID: {book.BookId} | " +
                    $"Title: {book.Title} | " +
                    $"Author: {book.Author} | " +
                    $"Category: {book.Category?.Category_Name} | " +
                    $"Copies: {book.BookCopies?.Count ?? 0}"
                );
            }
        }

        private void ViewAvailableBooks()
        {
            Console.WriteLine("\nAvailable Categories (Enter 0 for All Books):");
            var categories = _bookService.GetAllCategories();
            foreach (var category in categories)
            {
                Console.WriteLine($"{category.CategoryId}. {category.Category_Name}");
            }

            Console.Write("\nEnter Category Id : ");
            if (!int.TryParse(Console.ReadLine(), out int categoryId))
            {
                ConsoleHelper.PrintError("Invalid Category Id format.");
                return;
            }

            ICollection<LibManageModelLibrary.Models.Book> books;
            if (categoryId == 0)
            {
                books = _bookService.GetAllBooks();
            }
            else
            {
                books = _bookService.GetBooksByCategory(categoryId);
            }

            if (books.Count == 0)
            {
                Console.WriteLine("\nNo books found.");
                return;
            }

            ConsoleHelper.PrintHeading($"\n===== AVAILABLE BOOKS =====");
            foreach (var book in books)
            {
                var availableCopies = book.BookCopies?.Count(c => c.Status == LibManageModelLibrary.Enums.BookCopyStatus.Available) ?? 0;
                if (availableCopies > 0)
                {
                    Console.WriteLine($"ID: {book.BookId} | Title: {book.Title} | Author: {book.Author} | Available: {availableCopies}");
                }
            }
        }

        private void SearchBooks()
        {
            Console.Write("Enter search term (Title, Author or Category): ");
            string term = Console.ReadLine();
            var books = _bookService.SearchBooks(term);
            if (books.Count == 0)
            {
                Console.WriteLine("No books found.");
                return;
            }
            foreach (var book in books)
            {
                Console.WriteLine($"ID: {book.BookId} | Title: {book.Title} | Author: {book.Author} | Category: {book.Category?.Category_Name}");
            }
        }

        private void MarkCopyDamaged()
        {
            try
            {
                Console.WriteLine("\nAvailable Categories:");
                var categories = _bookService.GetAllCategories();
                foreach (var category in categories)
                {
                    Console.WriteLine($"{category.CategoryId}. {category.Category_Name}");
                }

                Console.Write("\nEnter Category Id : ");
                if (!int.TryParse(Console.ReadLine(), out int categoryId))
                    throw new Exception("Invalid Category Id format.");

                var books = _bookService.GetBooksByCategory(categoryId);
                if (books.Count == 0)
                {
                    Console.WriteLine("No books found in this category.");
                    return;
                }

                ConsoleHelper.PrintHeading($"\n===== BOOKS IN CATEGORY {categoryId} =====");
                foreach (var book in books)
                {
                    Console.WriteLine($"ID: {book.BookId} | Title: {book.Title} | Copies: {book.BookCopies?.Count ?? 0}");
                }

                Console.Write("\nEnter Book Id : ");
                if (!int.TryParse(Console.ReadLine(), out int bookId))
                    throw new Exception("Invalid Book Id format.");

                var selectedBook = books.FirstOrDefault(b => b.BookId == bookId);
                if (selectedBook == null || selectedBook.BookCopies == null || selectedBook.BookCopies.Count == 0)
                {
                    ConsoleHelper.PrintError("Book not found or has no copies.");
                    return;
                }

                ConsoleHelper.PrintHeading($"\n===== COPIES FOR BOOK '{selectedBook.Title}' =====");
                foreach (var copy in selectedBook.BookCopies)
                {
                    Console.WriteLine($"Copy ID: {copy.CopyId} | Status: {copy.Status}");
                }

                Console.Write("\nEnter Book Copy ID: ");
                if (!int.TryParse(Console.ReadLine(), out int copyId)) throw new Exception("Invalid format.");

                Console.WriteLine("1. Damaged");
                Console.WriteLine("2. Unavailable");
                Console.Write("Select Status: ");
                if (!int.TryParse(Console.ReadLine(), out int statusChoice)) throw new Exception("Invalid format.");
                var status = statusChoice == 1 ? LibManageModelLibrary.Enums.BookCopyStatus.Damaged : LibManageModelLibrary.Enums.BookCopyStatus.Unavailable;

                bool result = _bookService.UpdateBookCopyStatus(copyId, status);
                if (result)
                    ConsoleHelper.PrintSuccess("Copy status updated successfully.");
                else
                    ConsoleHelper.PrintError("Failed to update copy status.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nERROR : {ex.Message}");
            }
        }
    }
}