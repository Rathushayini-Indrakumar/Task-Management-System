using Task_Management_System.Models;

namespace Task_Management_System.Services
{
    public interface ITaskService
    {
        List<TaskItem> GetAllTasks();

        TaskItem GetTaskById(int id);

        bool AddTask(TaskItem task);

        bool UpdateTask(TaskItem task);

        bool DeleteTask(int id);
    }
}