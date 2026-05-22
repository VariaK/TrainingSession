using System;

namespace LibManageFEApplication.Misc
{
    public class InvalidMenuChoiceException : Exception
    {
        public InvalidMenuChoiceException() : base("The input was not in a correct format. Please enter a valid number.") { }

        public InvalidMenuChoiceException(string message) : base(message) { }
    }
}

namespace LibManageBLLibrary.CustomExceptions
{
    public class UserNotFoundException : Exception
    {
        public UserNotFoundException() : base("User not found") { }
        public UserNotFoundException(string message) : base(message) { }
    }

    public class InvalidPasswordException : Exception
    {
        public InvalidPasswordException() : base("Invalid password") { }
        public InvalidPasswordException(string message) : base(message) { }
    }

    public class MemberNotFoundException : Exception
    {
        public MemberNotFoundException() : base("Member not found") { }
        public MemberNotFoundException(string message) : base(message) { }
    }

    public class MemberInactiveException : Exception
    {
        public MemberInactiveException() : base("Member is inactive") { }
        public MemberInactiveException(string message) : base(message) { }
    }

    public class PendingFineExceedsLimitException : Exception
    {
        public PendingFineExceedsLimitException() : base("Pending fine exceeds ₹500") { }
        public PendingFineExceedsLimitException(string message) : base(message) { }
    }

    public class BorrowingLimitExceededException : Exception
    {
        public BorrowingLimitExceededException() : base("Borrowing limit exceeded") { }
        public BorrowingLimitExceededException(string message) : base(message) { }
    }

    public class BookCopyNotFoundException : Exception
    {
        public BookCopyNotFoundException() : base("Book copy not found") { }
        public BookCopyNotFoundException(string message) : base(message) { }
    }

    public class BookCopyUnavailableException : Exception
    {
        public BookCopyUnavailableException() : base("Book copy unavailable") { }
        public BookCopyUnavailableException(string message) : base(message) { }
    }

    public class DuplicateActiveBorrowingException : Exception
    {
        public DuplicateActiveBorrowingException() : base("You have already borrowed this book") { }
        public DuplicateActiveBorrowingException(string message) : base(message) { }
    }

    public class BorrowingNotFoundException : Exception
    {
        public BorrowingNotFoundException() : base("Borrowing not found") { }
        public BorrowingNotFoundException(string message) : base(message) { }
    }

    public class CategoryNotFoundException : Exception
    {
        public CategoryNotFoundException() : base("Category not found") { }
        public CategoryNotFoundException(string message) : base(message) { }
    }
}