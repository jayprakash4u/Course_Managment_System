using Microsoft.EntityFrameworkCore;
using Online_Course_Managment_System_Api.Data;
using Online_Course_Managment_System_Api.Entities;
using Online_Course_Managment_System_Api.Repositories.Interfaces;

namespace Online_Course_Managment_System_Api.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<User> CreateUserAsync(User user)
        {
           await  _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user= await _context.Users.FindAsync(id);
            if (user == null)
                return false;

            _context.Users.Remove(user);
           await  _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
           return await  _context.Users
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
           return await  _context.Users
                  .AsNoTracking()
                  .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
           return await _context.Users
                 .AsNoTracking()
                 .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async  Task<User> UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
           await  _context.SaveChangesAsync();
            return user;
        }
    }
}
