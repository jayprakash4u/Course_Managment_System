using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Online_Course_Managment_System_Api.DTOs.Lessons;
using Online_Course_Managment_System_Api.Services.Interfaces;

namespace Online_Course_Managment_System_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LessonController : ControllerBase
    {
        private readonly ILessonService _lessonService;
        private readonly ILogger<LessonController> _logger;

        public LessonController(ILessonService lessonService, ILogger<LessonController> logger)
        {
            _lessonService = lessonService;
            _logger = logger;
        }

        [HttpGet]
        [ResponseCache(Duration = 30)]
        public async Task<ActionResult<IEnumerable<LessonResponse>>> GetAllLessons()
        {
            _logger.LogInformation("Fetching all Lessons");
            var lesson = await _lessonService.GetAllLessonsAsync();
            return Ok(lesson);
        }

        [HttpGet("{id}")]
        [ResponseCache(Duration = 30)]
        public async Task<ActionResult<LessonResponse>> GetLessonById(int id)
        {
            _logger.LogInformation("Fetching lessons with ID : {Id}", id);
            var lesson = await _lessonService.GetLessonByIdAsync(id);
            if (lesson == null)
            {
                _logger.LogWarning("Lesson with ID {Id} not found", id);
                return NotFound();
            }

            return Ok(lesson);
        }

        [HttpPost]
        public async Task<ActionResult<LessonResponse>> CreateLesson([FromBody] CreateLessonRequest request)
        {
            _logger.LogInformation("Creating new lesson for module ID: {moduleId}", request.ModuleId);
            var lesson = await _lessonService.CreateLessonAsync(request);
            _logger.LogInformation("Lesson created with ID : {Id}", lesson.Id);
            return CreatedAtAction(nameof(GetLessonById), new { id = lesson.Id }, lesson);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<LessonResponse>> UpdateLesson(int id, [FromBody] UpdateLessonRequest request)
        {
            _logger.LogInformation("Updating lesson with ID: {Id}", id);
            try
            {
                var lesson = await _lessonService.UpdateLessonAsync(id, request);
                _logger.LogInformation("Lesson with ID {Id} updated successfully", id);
                return Ok(lesson);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning("Lesson with ID {Id} not found", id);
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLesson(int id)
        {
            _logger.LogInformation("Deleting lesson with ID : {Id}", id);
            var result = await _lessonService.DeleteLessonAsync(id);
            if (!result)
            {
                _logger.LogWarning("Lesson with ID {Id} not found for deletion", id);
                return NotFound();
            }
            _logger.LogInformation("Lesson with ID {Id} deleted successfully", id);
            return NoContent();
        }
    }
}
