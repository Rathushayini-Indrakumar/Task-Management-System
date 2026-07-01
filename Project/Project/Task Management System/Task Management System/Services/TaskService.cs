using Task_Management_System.Models;
using Task_Management_System.Repositories;

namespace Task_Management_System.Services
{
    public class TaskService : ITaskService
    {

        private readonly ITaskRepository _taskRepository;


        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }



        public List<TaskItem> GetAllTasks()
        {
            return _taskRepository.GetAllTasks();
        }



        public TaskItem GetTaskById(int id)
        {

            if (id <= 0)
            {
                return null;
            }


            return _taskRepository.GetTaskById(id);

        }




        public bool AddTask(TaskItem task)
        {

            if (string.IsNullOrEmpty(task.Title))
            {
                return false;
            }


            if (string.IsNullOrEmpty(task.Status))
            {
                return false;
            }


            if (task.UserId <= 0)
            {
                return false;
            }


            return _taskRepository.AddTask(task);

        }





        public bool UpdateTask(TaskItem task)
        {

            if (task.TaskId <= 0)
            {
                return false;
            }


            return _taskRepository.UpdateTask(task);

        }





        public bool DeleteTask(int id)
        {

            if (id <= 0)
            {
                return false;
            }


            return _taskRepository.DeleteTask(id);

        }


    }
}