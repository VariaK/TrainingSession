using LibManageModelLibrary.Enums;

namespace LibManageModelLibrary.Models
{
    public class BookCopy
    {
        public int CopyId { get; set; }
        public int BookId { get; set; }
        public BookCopyStatus Status { get; set; } = BookCopyStatus.Available;
        public DateTime AddedDate { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Book? Book { get; set; }
        public ICollection<Borrowing>? Borrowings { get; set; }
    }
}