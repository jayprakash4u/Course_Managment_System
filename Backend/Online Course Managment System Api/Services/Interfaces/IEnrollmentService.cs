using Online_Course_Managment_System_Api.DTOs.Enrollments;

namespace Online_Course_Managment_System_Api.Services.Interfaces
{
    public interface IEnrollmentService
    {
        Task<IEnumerable<EnrollmentResponse>> GetAllEnrollmentsAsync();
        Task<EnrollmentResponse?> GetEnrollmentByIdAsync(int id);
        Task<IEnumerable<EnrollmentResponse>> GetEnrollmentsByStudentAsync(int studentId);
        Task<IEnumerable<EnrollmentResponse>> GetEnrollmentsByCourseAsync(int courseId);
        Task<EnrollmentResponse?> GetEnrollmentByStudentAndCourseAsync(int studentId, int courseId);
        Task<EnrollmentResponse> CreateEnrollmentAsync(CreateEnrollmentRequest request);
        Task<EnrollmentResponse> UpdateEnrollmentAsync(int id, UpdateEnrollmentRequest request);
        Task<bool> DeleteEnrollmentAsync(int id);
    }
}
