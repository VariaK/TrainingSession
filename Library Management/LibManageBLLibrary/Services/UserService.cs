using LibManageBLLibrary.Interfaces;
using LibManageDALLibrary.Interfaces;
using LibManageDALLibrary.Repositories;
using LibManageModelLibrary.Models;
using LibManageBLLibrary.CustomExceptions;

namespace LibManageBLLibrary.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService()
        {
            _userRepository = new UserRepository();
        }

        public User Register(User user)
        {
            return _userRepository.AddUser(user);
        }

        public User Login(
            string username,
            string password
        )
        {
            var user =
                _userRepository.GetUserByUsername(
                    username
                );

            if (user == null)
                throw new UserNotFoundException();

            if (user.Password != password)
                throw new InvalidPasswordException();

            return user;
        }
    }
}