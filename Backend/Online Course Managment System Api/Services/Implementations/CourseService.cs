using AutoMapper;
using Online_Course_Managment_System_Api.DTOs.Courses;
using Online_Course_Managment_System_Api.Entities;
using Online_Course_Managment_System_Api.Repositories.Interfaces;
using Online_Course_Managment_System_Api.Services.Interfaces;

namespace Online_Course_Managment_System_Api.Services.Implementations
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;
        private readonly IMapper _mapper;

        public CourseService(ICourseRepository courseRepository, IMapper mapper)
        {
            _courseRepository = courseRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CourseResponse>> GetAllCoursesAsync()
        {
            var courses = await _courseRepository.GetAllCoursesAsync();
            return _mapper.Map<IEnumerable<CourseResponse>>(courses);
        }

        public async Task<CourseResponse?> GetCourseByIdAsync(int id)
        {
            var course = await _courseRepository.GetCourseByIdAsync(id);
            if (course == null)
                return null;
            return _mapper.Map<CourseResponse>(course);
        }

        public async Task<CourseResponse?> GetCourseWithModulesAsync(int id)
        {
            var course = await _courseRepository.GetCourseWithModulesAsync(id);
            if (course == null)
                return null;
            return _mapper.Map<CourseResponse>(course);
        }

        public async Task<IEnumerable<CourseResponse>> GetCoursesByInstructorAsync(int instructorId)
        {
            var courses = await _courseRepository.GetCoursesByInstructorAsync(instructorId);
            return _mapper.Map<IEnumerable<CourseResponse>>(courses);
        }

        public async Task<CourseResponse> CreateCourseAsync(CreateCourseRequest request)
        {
            var course = _mapper.Map<Course>(request);
            var createdCourse = await _courseRepository.CreateCourseAsync(course);
            return _mapper.Map<CourseResponse>(createdCourse);
        }

        public async Task<CourseResponse> UpdateCourseAsync(int id, UpdateCourseRequest request)
        {
            var course = await _courseRepository.GetCourseByIdAsync(id);
            if (course == null)
                throw new KeyNotFoundException($"Course with ID {id} not found");
            _mapper.Map(request, course);
            var updatedCourse = await _courseRepository.UpdateCourseAsync(course);
            return _mapper.Map<CourseResponse>(updatedCourse);
        }

        public async Task<bool> DeleteCourseAsync(int id)
        {
            return await _courseRepository.DeleteCourseAsync(id);
        }
    }
}
