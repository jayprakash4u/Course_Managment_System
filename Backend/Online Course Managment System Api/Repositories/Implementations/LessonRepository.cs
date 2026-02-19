using Microsoft.EntityFrameworkCore;
using Online_Course_Managment_System_Api.Data;
using Online_Course_Managment_System_Api.Entities;
using Online_Course_Managment_System_Api.Repositories.Interfaces;

namespace Online_Course_Managment_System_Api.Repositories.Implementations
{
    public class LessonRepository : ILessonRepository
    {
        private readonly ApplicationDbContext _context;
        public LessonRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<Lesson> CreateLessonAsync(Lesson lesson)
        {
            await _context.Lessons.AddAsync(lesson);
            await _context.SaveChangesAsync();
            return lesson;
        }

        public async Task<bool> DeleteLessonAsync(int id)
        {
           var lesson=await _context.Lessons.FindAsync(id);
            if (lesson == null)
                return false;
            _context.Lessons.Remove(lesson);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Lesson>> GetAllLessonsAsync()
        {
           return await _context.Lessons
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Lesson?> GetLessonByIdAsync(int id)
        {

            return await _context.Lessons
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<IEnumerable<Lesson>> GetLessonsByModuleAsync(int moduleId)
        {
           return await  _context.Lessons
                 .Where(e => e.ModuleId == moduleId)
                 .AsNoTracking()
                 .ToListAsync();
        }

        public async Task<Lesson> UpdateLessonAsync(Lesson lesson)
        {
            _context.Lessons.Update(lesson);
          await _context.SaveChangesAsync();
            return lesson;
        }
    }
}
