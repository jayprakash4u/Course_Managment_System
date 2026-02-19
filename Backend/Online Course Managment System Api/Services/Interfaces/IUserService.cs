using Online_Course_Managment_System_Api.DTOs.Users;

namespace Online_Course_Managment_System_Api.Services.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserResponse>> GetAllUserAsync();
        Task<UserResponse?> GetUserByIdAsync(int id);
        Task<UserResponse?> GetUserByEmailAsync(string email);
        Task<UserResponse> CreateUserAsync(CreateUserRequest request);
        Task<UserResponse> UpdateUserASync(int id, UpdateUserRequest request);
        Task<bool> DeleteUserASync(int id);
        Task<bool> ValidatePasswordAsync(string email, string password);
        Task<string> GenerateTokenAsync(int userId, string email, string role);
    }
}
