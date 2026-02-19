using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Online_Course_Managment_System_Api.DTOs.Enrollments;
using Online_Course_Managment_System_Api.Services.Interfaces;

namespace Online_Course_Managment_System_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EnrollmentController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;
        private readonly ILogger<EnrollmentController> _logger;

        public EnrollmentController(IEnrollmentService enrollmentService,ILogger<EnrollmentController>logger)
        {
            _enrollmentService = enrollmentService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EnrollmentResponse>>> GetAllEnrollment()
        {
            _logger.LogInformation("Fetching all Enrollments");
            var enrollment=await _enrollmentService.GetAllEnrollmentsAsync();
            return Ok(enrollment);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EnrollmentResponse>> GetEnrollmentById(int id)
        {
            _logger.LogInformation("Fetching enrollment with ID : {Id}",id);
          var enrollment=await   _enrollmentService.GetEnrollmentByIdAsync(id);
            if(enrollment==null)
            {
                _logger.LogWarning("Enrollment with ID {Id} not found", id);
                return NotFound();
            }
            return Ok(enrollment);
        }

        [HttpGet("student/{studentId}")]
        public async Task<ActionResult<IEnumerable<EnrollmentResponse>>> GetEnrollmentByStudent(int studentId)
        {
            _logger.LogInformation("Fetching enrollments for student ID : {Id}", studentId);
           var enrollments = await  _enrollmentService.GetEnrollmentsByStudentAsync(studentId);
            return Ok(enrollments);
        }

        [HttpGet("course/{courseId}")]
        public async Task<ActionResult<IEnumerable<EnrollmentResponse>>> GetEnrollmentByCourse(int courseId)
        {
            _logger.LogInformation("Fetching enrollment for course ID : {courseId}", courseId);
            var enrollments = await _enrollmentService.GetEnrollmentsByCourseAsync(courseId);
            return Ok(enrollments);
        }

        [HttpGet("student/{studentId}/course/{courseId}")]
        public async Task<ActionResult<EnrollmentResponse>> GetEnrollmentByStudentAndCourse(int studentId,int courseId)
        {
            _logger.LogInformation("Fetching enrollment for student for student ID : {StudentId} and course ID : {CourseId}", studentId, courseId);
            var enrollment = await _enrollmentService.GetEnrollmentByStudentAndCourseAsync(studentId, courseId);
            if (enrollment == null)
            {
                _logger.LogInformation("Enrollment not found for student ID : {StudentID} and course ID : {CourseID}", studentId, courseId);
                return NotFound();

            }
            return Ok(enrollment);
        }

        [HttpPost]
        public async Task<ActionResult<EnrollmentResponse>> CreateEnrollment([FromBody] CreateEnrollmentRequest request)
        {
            _logger.LogInformation("Creating new enrollment for student ID : {StudentId} and course ID : {CourseId}", request.StudentId, request.CourseId);
            var enrollment = await _enrollmentService.CreateEnrollmentAsync(request);
            _logger.LogInformation("Enrollment created with ID : {Id}", enrollment.Id);
            return CreatedAtAction(nameof(GetEnrollmentById), new { id = enrollment.Id }, enrollment);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<EnrollmentResponse>> UpdateEnrollment(int id, [FromBody] UpdateEnrollmentRequest request)
        {
            _logger.LogInformation("updating enrollment with ID :{Id} ", id);
            try
            {
                var enrollmet = await _enrollmentService.UpdateEnrollmentAsync(id, request);
                _logger.LogInformation("Enrollment with ID {Id} updated successfully", id);
                return Ok(enrollmet);
            }
            catch(KeyNotFoundException ex)
            {
                _logger.LogInformation("Enrollment with ID {Id} not found ", id);
                return NotFound();

            }
        
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEnrollment(int id)
        {
            _logger.LogInformation("Deleting enrollment with ID: {Id}", id);
           var result= await _enrollmentService.DeleteEnrollmentAsync(id);

            if(!result)
            {
                _logger.LogWarning("Enrollment with ID {Id} not found ", id);
                return NotFound();
            }
            _logger.LogInformation("Enrollment with ID {Id} deleted successfully",id);
            return NoContent();
        }
    }
}
