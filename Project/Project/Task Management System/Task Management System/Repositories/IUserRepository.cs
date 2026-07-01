using Task_Management_System.Models;

namespace Task_Management_System.Repositories
{
    public interface IUserRepository
    {
        List<User> GetAllUsers();

        User GetUserById(int id);

        bool AddUser(User user);
    }
}
