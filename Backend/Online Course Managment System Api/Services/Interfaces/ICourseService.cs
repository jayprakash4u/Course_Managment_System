using Online_Course_Managment_System_Api.DTOs.Courses;

namespace Online_Course_Managment_System_Api.Services.Interfaces
{
    public interface ICourseService
    {
        Task<IEnumerable<CourseResponse>> GetAllCoursesAsync();
        Task<CourseResponse?> GetCourseByIdAsync(int id);
        Task<CourseResponse?> GetCourseWithModulesAsync(int id);
        Task<IEnumerable<CourseResponse>> GetCoursesByInstructorAsync(int instructorId);
        Task<CourseResponse> CreateCourseAsync(CreateCourseRequest request);
        Task<CourseResponse> UpdateCourseAsync(int id, UpdateCourseRequest request);
        Task<bool> DeleteCourseAsync(int id);
    }
}
