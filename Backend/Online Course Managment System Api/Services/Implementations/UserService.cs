using System.IdentityModel.Tokens.Jwt;
using AutoMapper;
using BCrypt.Net;
using Online_Course_Managment_System_Api.DTOs.Users;
using Online_Course_Managment_System_Api.Entities;
using Online_Course_Managment_System_Api.Helpers;
using Online_Course_Managment_System_Api.Repositories.Interfaces;
using Online_Course_Managment_System_Api.Services.Interfaces;

namespace Online_Course_Managment_System_Api.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly JwtHelper _jwtHelper;

        public UserService(IUserRepository userRepository, IMapper mapper, JwtHelper jwtHelper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _jwtHelper = jwtHelper;
        }
        public async Task<UserResponse> CreateUserAsync(CreateUserRequest request)
        {
           var existingUser = await _userRepository.GetUserByEmailAsync(request.Email);
           if (existingUser != null)
               throw new InvalidOperationException($"User with email {request.Email} already exists");
           
           var user= _mapper.Map<User>(request);
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
            var createdUser=await _userRepository.CreateUserAsync(user);
            return _mapper.Map<UserResponse>(createdUser);
        }

        public async Task<bool> DeleteUserASync(int id)
        {
            var existingUser = await _userRepository.GetUserByIdAsync(id);
            if (existingUser == null)
                throw new KeyNotFoundException($"User with ID {id} not found");
            
            return await _userRepository.DeleteUserAsync(id);
            
        }

        public async Task<IEnumerable<UserResponse>> GetAllUserAsync()
        {
           var users = await _userRepository.GetAllUsersAsync();
            return _mapper.Map<IEnumerable<UserResponse>>(users);
        }

        public async Task<UserResponse?> GetUserByEmailAsync(string email)
        {
           var user=await _userRepository.GetUserByEmailAsync(email);
            if (user == null)
                return null;
            return _mapper.Map<UserResponse>(user);
        }

        public async Task<UserResponse?> GetUserByIdAsync(int id)
        {
           var user=await _userRepository.GetUserByIdAsync(id);
            if (user == null)
                return null;
            return _mapper.Map<UserResponse>(user);
        }

        public async Task<UserResponse> UpdateUserASync(int id, UpdateUserRequest request)
        {
           var user=await _userRepository.GetUserByIdAsync(id);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {id} not found");
            _mapper.Map(request, user);
            var updateUser = await _userRepository.UpdateUserAsync(user);
            return _mapper.Map<UserResponse>(updateUser);


        }
        public async Task<bool> ValidatePasswordAsync(string email,string password)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);
            if (user == null) return false;
            return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
        }

        public async Task<string> GenerateTokenAsync(int userId, string email, string role)
        {
            return _jwtHelper.GenerateToken(userId, email, role);
        }
    }
}
