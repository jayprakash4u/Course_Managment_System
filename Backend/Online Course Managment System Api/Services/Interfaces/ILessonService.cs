using Online_Course_Managment_System_Api.DTOs.Lessons;

namespace Online_Course_Managment_System_Api.Services.Interfaces
{
    public interface ILessonService
    {
        Task<IEnumerable<LessonResponse>> GetAllLessonsAsync();
        Task<LessonResponse?> GetLessonByIdAsync(int id);
        Task<IEnumerable<LessonResponse>> GetLessonsByModuleAsync(int moduleId);
        Task<LessonResponse> CreateLessonAsync(CreateLessonRequest request);
        Task<LessonResponse> UpdateLessonAsync(int id, UpdateLessonRequest request);
        Task<bool> DeleteLessonAsync(int id);
    }
}
