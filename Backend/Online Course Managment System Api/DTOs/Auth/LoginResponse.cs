using Online_Course_Managment_System_Api.DTOs.Users;

namespace Online_Course_Managment_System_Api.DTOs.Auth
{
    public class LoginResponse
    {
        public string Token { get; set; } = null!;
        public DateTime ExpiresAt { get; set; }
        public UserResponse User { get; set; } = null!;
    }
}
