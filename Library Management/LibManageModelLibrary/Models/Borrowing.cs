using LibManageModelLibrary.Enums;

namespace LibManageModelLibrary.Models
{
    public class Borrowing
    {
        public int BorrowingId { get; set; }
        public int MemberId { get; set; } //FK
        public int CopyId { get; set; } //FK
        public DateTime BorrowDate { get; set; } = DateTime.UtcNow;
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public BorrowStatus Status { get; set; } = BorrowStatus.Borrowed;
        public decimal FineAmount { get; set; } = 0;
        public Member? Member { get; set; }
        public BookCopy? BookCopy { get; set; }
        public ICollection<FinePayment>? FinePayments { get; set; }
    }
}