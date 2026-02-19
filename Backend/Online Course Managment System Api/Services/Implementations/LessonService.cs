using AutoMapper;
using Online_Course_Managment_System_Api.DTOs.Lessons;
using Online_Course_Managment_System_Api.Entities;
using Online_Course_Managment_System_Api.Repositories.Interfaces;
using Online_Course_Managment_System_Api.Services.Interfaces;

namespace Online_Course_Managment_System_Api.Services.Implementations
{
    public class LessonService : ILessonService
    {

        private readonly ILessonRepository _lessonRepository;
        private readonly IMapper _mapper;

        public LessonService(ILessonRepository lessonRepository, IMapper mapper)
        {
            _lessonRepository = lessonRepository;
            _mapper = mapper;
        }
        public async  Task<LessonResponse> CreateLessonAsync(CreateLessonRequest request)
        {
            var lesson=_mapper.Map<Lesson>(request);
            var createLesson = await _lessonRepository.CreateLessonAsync(lesson);
            return _mapper.Map<LessonResponse>(createLesson);
        }

        public async  Task<bool> DeleteLessonAsync(int id)
        {
            return await _lessonRepository.DeleteLessonAsync(id);
        }

        public async Task<IEnumerable<LessonResponse>> GetAllLessonsAsync()
        {
            var lesson = await _lessonRepository.GetAllLessonsAsync();
            return _mapper.Map<IEnumerable<LessonResponse>>(lesson);
        }

        public async Task<LessonResponse?> GetLessonByIdAsync(int id)
        {
            var lesson = await _lessonRepository.GetLessonByIdAsync(id);
            if (lesson == null)
                return null;
            return _mapper.Map<LessonResponse>(lesson);
        }

        public async Task<IEnumerable<LessonResponse>> GetLessonsByModuleAsync(int moduleId)
        {
            var lesson = await _lessonRepository.GetLessonsByModuleAsync(moduleId);
            return _mapper.Map<IEnumerable<LessonResponse>>(lesson);
        }

        public async Task<LessonResponse> UpdateLessonAsync(int id, UpdateLessonRequest request)
        {
            var lesson = await _lessonRepository.GetLessonByIdAsync(id);
            if (lesson == null)
                throw new KeyNotFoundException($"Lesson with ID {id} not found");
            _mapper.Map(request, lesson);
            var updateLesson = await _lessonRepository.UpdateLessonAsync(lesson);
            return _mapper.Map<LessonResponse>(updateLesson);
        }
    }
}
