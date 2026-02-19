using Microsoft.AspNetCore.Mvc;
using Online_Course_Managment_System_Api.DTOs.Auth;
using Online_Course_Managment_System_Api.DTOs.Users;
using Online_Course_Managment_System_Api.Services.Interfaces;

namespace Online_Course_Managment_System_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            IUserService userService,
            IConfiguration configuration,
            ILogger<AuthController> logger)
        {
            _userService = userService;
            _configuration = configuration;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] loginRequest request)
        {
            _logger.LogInformation("Login attempt for email: {Email}", request.Email);

            var user = await _userService.GetUserByEmailAsync(request.Email);
            if (user == null)
            {
                _logger.LogWarning("Login failed: User not found - {Email}", request.Email);
                return Unauthorized(new { message = "Invalid credentials" });
            }

            var isValidPassword = await _userService.ValidatePasswordAsync(
                request.Email, request.Password);
            
            if (!isValidPassword)
            {
                _logger.LogWarning("Login failed: Invalid password for - {Email}", request.Email);
                return Unauthorized(new { message = "Invalid credentials" });
            }

            var token = await _userService.GenerateTokenAsync(user.Id, user.Email, user.Role);
            var expiresAt = DateTime.UtcNow.AddMinutes(
                int.Parse(_configuration["Jwt:ExpiryInMinutes"]!));

            _logger.LogInformation("Login successful for user: {Email}, Role: {Role}", 
                request.Email, user.Role);

            return Ok(new LoginResponse
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = user
            });
        }

        [HttpPost("register")]
        public async Task<ActionResult<LoginResponse>> Register([FromBody] CreateUserRequest request)
        {
            _logger.LogInformation("Registration attempt for email: {Email}", request.Email);

            var existingUser = await _userService.GetUserByEmailAsync(request.Email);
            if (existingUser != null)
            {
                return BadRequest(new { message = "Email already registered" });
            }

            var user = await _userService.CreateUserAsync(request);
            var token = await _userService.GenerateTokenAsync(user.Id, user.Email, user.Role);
            var expiresAt = DateTime.UtcNow.AddMinutes(
                int.Parse(_configuration["Jwt:ExpiryInMinutes"]!));

            _logger.LogInformation("Registration successful for user: {Email}", request.Email);

            return Ok(new LoginResponse
            {
                Token = token,
                ExpiresAt = expiresAt,
                User = user
            });
        }
    }
}
