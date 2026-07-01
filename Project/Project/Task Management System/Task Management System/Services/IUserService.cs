using Task_Management_System.Models;

namespace Task_Management_System.Services
{
    public interface IUserService
    {
        List<User> GetAllUsers();

        User GetUserById(int id);

        bool AddUser(User user);
    }
}
