using LibManageModelLibrary.Enums;

namespace LibManageModelLibrary.Models
{
    public class FinePayment
    {
        public int PaymentId { get; set; }
        public int MemberId { get; set; } //FK
        public int BorrowingId { get; set; } //FK
        public decimal AmountPaid { get; set; }
        public FineType FineType { get; set; } = FineType.LateFee;
        public FinePaymentStatus PaidStatus { get; set; } = FinePaymentStatus.Pending;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? PaidDate { get; set; }
        public string Notes { get; set; } = string.Empty;
        public Member? Member { get; set; }
        public Borrowing? Borrowing { get; set; }
    }
}