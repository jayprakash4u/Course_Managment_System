using Microsoft.EntityFrameworkCore;
using Online_Course_Managment_System_Api.Data;
using Online_Course_Managment_System_Api.Entities;
using Online_Course_Managment_System_Api.Repositories.Interfaces;

namespace Online_Course_Managment_System_Api.Repositories.Implementations
{
    public class ModuleRepository : IModuleRepository
    {
        private readonly ApplicationDbContext _context;
        public ModuleRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Module> CreateModuleAsync(Module module)
        {
            await _context.Modules.AddAsync(module);
            await _context.SaveChangesAsync();
            return module;
        }

        public async Task<bool> DeleteModuleAsync(int id)
        {
            var module = await _context.Modules.FindAsync(id);
            if (module == null)
                return false;
            _context.Modules.Remove(module);
           await  _context.SaveChangesAsync();
            return true;
        }

        public async  Task<IEnumerable<Module>> GetAllModulesAsync()
        {
           return await  _context.Modules
                 .AsNoTracking()
                 .ToListAsync();
        }

        public async Task<Module?> GetModuleByIdAsync(int id)
        {
           return await _context.Modules
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<Module>> GetModulesByCourseAsync(int courseId)
        {
           return await  _context.Modules
                .Where(e => e.CourseId == courseId)
                .AsNoTracking()
                .ToListAsync();
                
        }

        public async Task<Module?> GetModuleWithLessonsAsync(int id)
        {
           return await _context.Modules
                .Include(m => m.Lessons)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Module> UpdateModuleAsync(Module module)
        {
            _context.Modules.Update(module);
                await _context.SaveChangesAsync();
            return module;
        }
    }
}
