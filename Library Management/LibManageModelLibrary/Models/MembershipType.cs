namespace LibManageModelLibrary.Models
{
    public class MembershipType
    {
        public int MembershipTypeId { get; set; } // PK
        public string Membership_Name { get; set; } = string.Empty;
        public int MaxBorrowBooks { get; set; }
        public int MaxBorrowDays { get; set; }
        public ICollection<Member>? Members { get; set; }
    }
}