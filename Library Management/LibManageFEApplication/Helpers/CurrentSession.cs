using LibManageModelLibrary.Models;

namespace LibManageFEApplication.Helpers
{
    public static class CurrentSession
    {
        public static User? LoggedInUser { get; set; }
    }
}