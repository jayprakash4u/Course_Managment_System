using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Online_Course_Managment_System_Api.DTOs.Users;
using Online_Course_Managment_System_Api.Services.Interfaces;

namespace Online_Course_Managment_System_Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserService userService, ILogger<UsersController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<UserResponse>>> GetAllUsers()
        {
            _logger.LogInformation("Fetching all users");
            var users = await _userService.GetAllUserAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserResponse>> GetUserById(int id)
        {
            _logger.LogInformation("Fetching user with ID: {id} ", id);
            var users = await _userService.GetUserByIdAsync(id);
            if(users == null)
            {
                _logger.LogWarning("user with ID {id} not found", id);
                return NotFound();
            }
            return Ok(users);
        }

        [HttpPost]
        public async Task<ActionResult<UserResponse>> CreateUser([FromBody] CreateUserRequest request)
        {
            _logger.LogInformation("Creating new user with email:{Email}", request.Email);
            var user = await _userService.CreateUserAsync(request);
            _logger.LogInformation("User created with ID : {id}", user.Id);
            return CreatedAtAction(nameof(GetUserById), new { id = user.Id }, user);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UserResponse>> UpdateUser(int id, [FromBody] UpdateUserRequest request)
        {
            _logger.LogInformation("Updating user with ID: {Id}", id);
            try
            {
                var user = await _userService.UpdateUserASync(id, request);
                _logger.LogInformation("User with ID {Id} update successfully", id);
                return Ok(user);
            }
            catch(KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "User with ID {id} not found ", id);
                return NotFound();
            }
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult>DeleteUser(int id)
        {
            _logger.LogInformation("Deleting the user with ID: {Id}", id);
            var result = await _userService.DeleteUserASync(id);
            if (!result)
            {
                _logger.LogWarning("User with ID {Id} not found deletion", id);
                return NotFound();
            }
            _logger.LogInformation("User with ID {Id} deleted successfully", id);
            return NoContent();
        }
    }
}
