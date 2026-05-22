using LibManageDALLibrary.Contexts;
using LibManageDALLibrary.Interfaces;
using LibManageModelLibrary.Models;

namespace LibManageDALLibrary.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly LibraryContext _context;

        public UserRepository()
        {
            _context = new LibraryContext();
        }

        public User AddUser(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();

            return user;
        }

        public User GetUserByUsername(string username)
        {
            return _context.Users
                .FirstOrDefault(
                    u => u.Username == username
                );
        }
    }
}