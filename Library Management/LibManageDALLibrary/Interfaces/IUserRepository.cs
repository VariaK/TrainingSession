using LibManageModelLibrary.Models;

namespace LibManageDALLibrary.Interfaces
{
    public interface IUserRepository
    {
        User AddUser(User user);

        User GetUserByUsername(string username);
    }
}