using Task_Management_System.Models;
using Task_Management_System.Repositories;

namespace Task_Management_System.Services
{
    public class UserService : IUserService
    {

        private readonly IUserRepository _userRepository;


        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }



        public List<User> GetAllUsers()
        {
            return _userRepository.GetAllUsers();
        }



        public User GetUserById(int id)
        {

            if (id <= 0)
            {
                return null;
            }


            return _userRepository.GetUserById(id);

        }



        public bool AddUser(User user)
        {

            if (string.IsNullOrEmpty(user.UserName))
            {
                return false;
            }


            if (string.IsNullOrEmpty(user.Email))
            {
                return false;
            }


            return _userRepository.AddUser(user);

        }

    }
}