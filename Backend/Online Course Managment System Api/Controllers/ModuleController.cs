using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Online_Course_Managment_System_Api.DTOs.Modules;
using Online_Course_Managment_System_Api.Services.Interfaces;

namespace Online_Course_Managment_System_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ModuleController : ControllerBase
    {
        private readonly IModuleService _moduleService;
        private readonly ILogger<ModuleController> _logger;

        public ModuleController(IModuleService moduleService, ILogger<ModuleController> logger)
        {
            _moduleService = moduleService;
            _logger = logger;
        }
        [HttpGet]
        [AllowAnonymous]
        [ResponseCache(Duration = 60, VaryByHeader = "Accept")]
        public async Task<ActionResult<IEnumerable<ModuleResponse>>> GetAllModules()
        {
            _logger.LogInformation("Fetching all Modules");
            var modules = await _moduleService.GetAllModulesAsync();
            return Ok(modules);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        [ResponseCache(Duration = 60, VaryByHeader = "Accept")]
        public async Task<ActionResult<ModuleResponse>> GetModuleById(int id)
        {
            _logger.LogInformation("Fetching module with ID : {Id}", id);
            var module = await _moduleService.GetModuleByIdAsync(id);
            if (module == null)
            {
                _logger.LogWarning("Module with ID {Id} not found", id);
                return NotFound();
            }
            return Ok(module);
        }

        [HttpGet("{id}/lessons")]
        [AllowAnonymous]
        [ResponseCache(Duration = 60, VaryByHeader = "Accept")]
        public async Task<ActionResult<ModuleResponse>> GetModuleWithLessons(int id)
        {
            _logger.LogInformation("Fetching module with lessons. Module ID : {Id}", id);
            var module = await _moduleService.GetModuleWithLessonsAsync(id);
            if (module == null)
            {
                _logger.LogWarning("Module with ID {Id} not found", id);
                return NotFound();
            }
            return Ok(module);
        }

        [HttpPost]
        public async Task<ActionResult<ModuleResponse>> CreateModule([FromBody] CreateModuleRequest request)
        {
            _logger.LogInformation("Creating new Module :{Title}", request.Title);
            var module = await _moduleService.CreateModuleAsync(request);
            _logger.LogInformation("Module created with ID : {Id}", module.Id);
            return CreatedAtAction(nameof(GetModuleById), new { id = module.Id }, module);
        }

        [HttpGet("course/{courseId}")]
        [AllowAnonymous]
        [ResponseCache(Duration = 60, VaryByHeader = "Accept")]
        public async Task<ActionResult<IEnumerable<ModuleResponse>>> GetModulesByCourse(int courseId)
        {
            _logger.LogInformation("Fetching modules for course ID : {courseId}", courseId);
            var modules = await _moduleService.GetModulesByCourseAsync(courseId);
            return Ok(modules);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ModuleResponse>> UpdateModule(int id, [FromBody] UpdateModuleRequest request)
        {
            _logger.LogInformation("Updating module with ID : {Id}", id);
            try
            {
                var module = await _moduleService.UpdateModuleAsync(id, request);
                _logger.LogInformation("Module with ID {Id} updated successfully", id);
                return Ok(module);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning("Module with ID {Id} not found", id);
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteModule(int id)
        {
            _logger.LogInformation("Deleting module with ID: {Id}", id);
            var result = await _moduleService.DeleteModuleAsync(id);
            if (!result)
            {
                _logger.LogWarning("Module with ID {Id} not found for deletion", id);
                return NotFound();
            }
            _logger.LogInformation("Module with ID {Id} deleted successfully", id);
            return NoContent();
        }
    }
}

