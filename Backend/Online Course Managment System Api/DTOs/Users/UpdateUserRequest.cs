namespace Online_Course_Managment_System_Api.DTOs.Users
{
    public class UpdateUserRequest
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Role { get; set; } = null!;
    }
}
