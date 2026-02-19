using AutoMapper;
using Online_Course_Managment_System_Api.DTOs.Enrollments;
using Online_Course_Managment_System_Api.Entities;
using Online_Course_Managment_System_Api.Repositories.Interfaces;
using Online_Course_Managment_System_Api.Services.Interfaces;

namespace Online_Course_Managment_System_Api.Services.Implementations
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly IMapper _mapper;
        
        public EnrollmentService(IEnrollmentRepository enrollmentRepository,IMapper mapper)
        {
            _enrollmentRepository = enrollmentRepository;
            _mapper = mapper;
        }
        public async  Task<EnrollmentResponse> CreateEnrollmentAsync(CreateEnrollmentRequest request)
        {
            var enrollment = _mapper.Map<Enrollment>(request);
            var createEnrollment = await _enrollmentRepository.CreateEnrollmentAsync(enrollment);
            return _mapper.Map<EnrollmentResponse>(createEnrollment);
        }

        public async Task<bool> DeleteEnrollmentAsync(int id)
        {
            return await _enrollmentRepository.DeleteEnrollmentAsync(id);
        }

        public async Task<IEnumerable<EnrollmentResponse>> GetAllEnrollmentsAsync()
        {
            var enrollment = await _enrollmentRepository.GetAllEnrollmentsAsync();
            return _mapper.Map<IEnumerable<EnrollmentResponse>>(enrollment);
        }

        public async  Task<EnrollmentResponse?> GetEnrollmentByIdAsync(int id)
        {
            var enrollment = await _enrollmentRepository.GetEnrollmentByIdAsync(id);
            if (enrollment == null)
                return null;
            return _mapper.Map<EnrollmentResponse>(enrollment);
        }

        public async Task<EnrollmentResponse?> GetEnrollmentByStudentAndCourseAsync(int studentId, int courseId)
        {
            var enrollment = await _enrollmentRepository.GetEnrollmentByStudentAndCourseAsync(studentId, courseId);
            if (enrollment == null)
                return null;
            return _mapper.Map<EnrollmentResponse>(enrollment);
        }

        public async  Task<IEnumerable<EnrollmentResponse>> GetEnrollmentsByCourseAsync(int courseId)
        {
            var enrollment = await _enrollmentRepository.GetEnrollmentsByCourseAsync(courseId);
            return _mapper.Map<IEnumerable<EnrollmentResponse>>(enrollment);
        }

        public async  Task<IEnumerable<EnrollmentResponse>> GetEnrollmentsByStudentAsync(int studentId)
        {
            var enrollment = await _enrollmentRepository.GetEnrollmentsByStudentAsync(studentId);
            return _mapper.Map<IEnumerable<EnrollmentResponse>>(enrollment);
        }

        public async  Task<EnrollmentResponse> UpdateEnrollmentAsync(int id, UpdateEnrollmentRequest request)
        {
            var enrollment = await _enrollmentRepository.GetEnrollmentByIdAsync(id);
            if (enrollment == null)
                throw new KeyNotFoundException($"Enrollment with {id} not found");
            _mapper.Map(request, enrollment);
            var updateEnrollment = await _enrollmentRepository.UpdateEnrollmentAsync(enrollment);
            return _mapper.Map<EnrollmentResponse>(updateEnrollment);
        }
            
    }
}
