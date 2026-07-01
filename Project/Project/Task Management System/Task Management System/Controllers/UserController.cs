using Microsoft.AspNetCore.Mvc;
using Task_Management_System.Models;
using Task_Management_System.Services;

namespace Task_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly IUserService _userService;


        public UserController(IUserService userService)
        {
            _userService = userService;
        }



        // GET: api/User
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var users = _userService.GetAllUsers();

            return Ok(users);
        }



        // GET: api/User/1
        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {

            var user = _userService.GetUserById(id);


            if (user == null)
            {
                return NotFound("User not found");
            }


            return Ok(user);

        }



        // POST: api/User
        [HttpPost]
        public IActionResult AddUser(User user)
        {

            bool result = _userService.AddUser(user);


            if (!result)
            {
                return BadRequest("Invalid user details");
            }


            return Ok("User created successfully");

        }

    }
}