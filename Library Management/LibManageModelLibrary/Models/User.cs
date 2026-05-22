using LibManageModelLibrary.Enums;

namespace LibManageModelLibrary.Models
{
    public class User
    {
        public int UserId { get; set; }

        public string Username { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public UserRole Role { get; set; }

        // Nullable for Admin
        public int? MemberId { get; set; }

        // Navigation Property
        public Member? Member { get; set; }
    }
}