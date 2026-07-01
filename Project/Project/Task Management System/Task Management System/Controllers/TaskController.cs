using Microsoft.AspNetCore.Mvc;
using Task_Management_System.Models;
using Task_Management_System.Services;

namespace Task_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {

        private readonly ITaskService _taskService;


        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }



        // GET: api/Task
        [HttpGet]
        public IActionResult GetAllTasks()
        {

            var tasks = _taskService.GetAllTasks();

            return Ok(tasks);

        }





        // GET: api/Task/1
        [HttpGet("{id}")]
        public IActionResult GetTaskById(int id)
        {

            var task = _taskService.GetTaskById(id);


            if (task == null)
            {
                return NotFound("Task not found");
            }


            return Ok(task);

        }





        // POST: api/Task
        [HttpPost]
        public IActionResult AddTask(TaskItem task)
        {

            bool result = _taskService.AddTask(task);


            if (!result)
            {
                return BadRequest("Invalid task details");
            }


            return Ok("Task created successfully");

        }





        // PUT: api/Task/1
        [HttpPut("{id}")]
        public IActionResult UpdateTask(int id, TaskItem task)
        {

            task.TaskId = id;


            bool result = _taskService.UpdateTask(task);


            if (!result)
            {
                return BadRequest("Task update failed");
            }


            return Ok("Task updated successfully");

        }





        // DELETE: api/Task/1
        [HttpDelete("{id}")]
        public IActionResult DeleteTask(int id)
        {

            bool result = _taskService.DeleteTask(id);


            if (!result)
            {
                return NotFound("Task not found");
            }


            return Ok("Task deleted successfully");

        }

    }
}