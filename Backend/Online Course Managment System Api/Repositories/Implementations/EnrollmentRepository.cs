using Microsoft.EntityFrameworkCore;
using Online_Course_Managment_System_Api.Data;
using Online_Course_Managment_System_Api.Entities;
using Online_Course_Managment_System_Api.Repositories.Interfaces;

namespace Online_Course_Managment_System_Api.Repositories.Implementations
{
    public class EnrollmentRepository:IEnrollmentRepository
    {
        private readonly ApplicationDbContext _context;

        public EnrollmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Enrollment> CreateEnrollmentAsync(Enrollment enrollment)
        {
            await _context.Enrollments.AddAsync(enrollment);
            await _context.SaveChangesAsync();
            return enrollment;
        }

        public async Task<bool> DeleteEnrollmentAsync(int id)
        {
            var enrollment=await _context.Enrollments.FindAsync(id);
            if (enrollment == null)
                return false;
            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Enrollment>> GetAllEnrollmentsAsync()
        {
           return  await _context.Enrollments
                .Include(e => e.Students)
                .Include(e => e.Course)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Enrollment?> GetEnrollmentByIdAsync(int id)
        {
           return await _context.Enrollments
                .Include(e => e.Students)
                .Include(e => e.Course)
                .AsNoTracking()
                .FirstOrDefaultAsync(e =>e.Id==id);
        }

        public async  Task<Enrollment?> GetEnrollmentByStudentAndCourseAsync(int studentId, int courseId)
        {
           return await _context.Enrollments
                  .AsNoTracking()
                  .FirstOrDefaultAsync(e => e.StudentId == studentId && e.CourseId == courseId);
        }

        public async Task<IEnumerable<Enrollment>> GetEnrollmentsByCourseAsync(int courseId)
        {
            return await _context.Enrollments
                .Where(e => e.CourseId == courseId)
                .Include(e => e.Students)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<Enrollment>> GetEnrollmentsByStudentAsync(int studentId)
        {
            return await _context.Enrollments
                   .Where(e => e.StudentId == studentId)
                   .Include(e => e.Course)
                   .AsNoTracking()
                   .ToListAsync();
        }

        public async  Task<Enrollment> UpdateEnrollmentAsync(Enrollment enrollment)
        {
            _context.Enrollments.Update(enrollment);
            await _context.SaveChangesAsync();
            return enrollment;
        }
    }
}
