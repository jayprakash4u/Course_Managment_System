using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Online_Course_Managment_System_Api.DTOs.Courses;
using Online_Course_Managment_System_Api.Services.Interfaces;

namespace Online_Course_Managment_System_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;
        private readonly ILogger<CourseController> _logger;

        public CourseController(ICourseService courseService,ILogger<CourseController> logger)
        {
            _courseService = courseService;
            _logger = logger;
        }

        [HttpGet]
        [AllowAnonymous]
        [ResponseCache(Duration = 60, VaryByHeader = "Accept")]
        public async Task<ActionResult<IEnumerable<CourseResponse>>> GetAllCourses()
        {
            _logger.LogInformation("Fetching all Courses");
            var courses = await _courseService.GetAllCoursesAsync();
            return Ok(courses);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        [ResponseCache(Duration = 60, VaryByHeader = "Accept")]
        public async Task<ActionResult<CourseResponse>> GetCourseById(int id)
        {
            _logger.LogInformation("Fetching course with ID : {Id}", id);
            var course = await _courseService.GetCourseByIdAsync(id);
            if(course==null)
            {
                _logger.LogWarning("Course with ID {Id} not found", id);
                return NotFound();
            }
            return Ok(course);
        }

        [HttpGet("{id}/modules")]
        [AllowAnonymous]
        [ResponseCache(Duration = 60, VaryByHeader = "Accept")]
        public async Task<ActionResult<CourseResponse>> GetCourseWithModules(int id)
        {
            _logger.LogInformation("Fetching course with modules.Course ID : {Id}", id);
            var course = await _courseService.GetCourseWithModulesAsync(id);
            if(course==null)
            {
                _logger.LogWarning("Course with ID {Id} not found", id);
                return NotFound();
            }
            return Ok(course);
        }

        [HttpGet("instructor/{instructorId}")]
        public async Task<ActionResult<IEnumerable<CourseResponse>>> GetCourseByInstructor(int instructorId)
        {
            _logger.LogInformation("Fetching courses for instructor ID: {InstructorId}", instructorId);
            var courses = await _courseService.GetCoursesByInstructorAsync(instructorId);
            return Ok(courses);
        }
        [HttpPost]
        [Authorize(Roles = "Instructor,Admin")]
        public async Task<ActionResult<CourseResponse>> CreateCourse([FromBody]CreateCourseRequest request)
        {
            _logger.LogInformation("Creating new courses: {Title}", request.Title);
            var course = await _courseService.CreateCourseAsync(request);
            _logger.LogInformation("Course created with ID:{Id}", course.Id);
            return CreatedAtAction(nameof(GetCourseById), new { id = course.Id }, course);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Instructor,Admin")]
        public async Task<ActionResult<CourseResponse>> UpdateCourse(int id, [FromBody] UpdateCourseRequest request)
        {
            _logger.LogInformation("Updating course with ID : {Id}", id);

            try
            {
                var course = await _courseService.UpdateCourseAsync(id, request);
                _logger.LogInformation("Course with ID {Id} updated Successfully", id);
                return Ok(course);
            }
            catch(KeyNotFoundException ex)
            {
                _logger.LogWarning("Updating course with ID: {Id}", id);
                return NotFound();
            }
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            _logger.LogInformation("Deleting course with ID : {Id}", id);
            var result = await _courseService.DeleteCourseAsync(id);
            if(!result)
            {
                _logger.LogWarning("Course with ID {Id} not found for deletion", id);
                return NotFound();
            }
            _logger.LogInformation("Course with ID {Id} deleted successfully", id);
            return NoContent();
        }
    }
}

