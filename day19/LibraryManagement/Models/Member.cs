namespace LibraryManagement.Models
{
    public class Member
    {
        public int MemberId { get; set; } // PK
        public string Member_Name { get; set; } = string.Empty;
        public string Member_Email { get; set; } = string.Empty;
        public string Member_Phone { get; set; } = string.Empty;
        public DateTime JoinDate { get; set; }
    }
}