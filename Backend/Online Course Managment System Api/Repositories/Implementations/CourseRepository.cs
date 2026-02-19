using Microsoft.EntityFrameworkCore;
using Online_Course_Managment_System_Api.Data;
using Online_Course_Managment_System_Api.Entities;
using Online_Course_Managment_System_Api.Repositories.Interfaces;

namespace Online_Course_Managment_System_Api.Repositories.Implementations
{
    public class CourseRepository : ICourseRepository
    {

        private readonly ApplicationDbContext _context;
        public CourseRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async  Task<Course> CreateCourseAsync(Course course)
        {
             await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();
            return course;


        }

        public async Task<bool> DeleteCourseAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
                return false;
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            return true;
        }

        public async  Task<IEnumerable<Course>> GetAllCoursesAsync()
        {
            return await _context.Courses
                .AsNoTracking()
                .ToListAsync();

        }

        public async Task<Course?> GetCourseByIdAsync(int id)
        {
            return await _context.Courses
                 .AsNoTracking()
                 .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Course>> GetCoursesByInstructorAsync(int instructorId)
        {
            return await _context.Courses
                 .Where(c => c.InstructorId == instructorId)
                 .AsNoTracking()
                 .ToListAsync();
        }

        public async Task<Course?> GetCourseWithModulesAsync(int id)
        {
           return  await _context.Courses
                .Include(c => c.Modules)
                .ThenInclude(m => m.Lessons)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Course> UpdateCourseAsync(Course course)
        {
             _context.Courses.Update(course);
            await _context.SaveChangesAsync();
            return course;
        }
    }
}
