namespace LibManageModelLibrary.Models
{
    public class Member
    {
        public int MemberId { get; set; } // PK
        public User? User { get; set; }
        public string Member_Name { get; set; } = string.Empty;
        public string Member_Email { get; set; } = string.Empty;
        public string Member_Phone { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime JoinDate { get; set; } = DateTime.UtcNow;

        public int MembershipTypeId { get; set; } // FK

        public MembershipType? MembershipType { get; set; }
        public ICollection<Borrowing>? Borrowings { get; set; }
        public ICollection<FinePayment>? FinePayments { get; set; }
    }
}