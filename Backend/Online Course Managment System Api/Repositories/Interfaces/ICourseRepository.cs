using Online_Course_Managment_System_Api.Entities;

namespace Online_Course_Managment_System_Api.Repositories.Interfaces
{
    public interface ICourseRepository
    {
        Task<IEnumerable<Course>> GetAllCoursesAsync();
        Task<Course?> GetCourseByIdAsync(int id);
        Task<Course?> GetCourseWithModulesAsync(int id);
        Task<IEnumerable<Course>> GetCoursesByInstructorAsync(int instructorId);
        Task<Course> CreateCourseAsync(Course course);
        Task<Course> UpdateCourseAsync(Course course);
        Task<bool> DeleteCourseAsync(int id);
    }
}
