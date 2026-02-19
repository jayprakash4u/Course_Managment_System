using Online_Course_Managment_System_Api.DTOs.Modules;

namespace Online_Course_Managment_System_Api.Services.Interfaces
{
    public interface IModuleService
    {
        Task<IEnumerable<ModuleResponse>> GetAllModulesAsync();
        Task<ModuleResponse?> GetModuleByIdAsync(int id);
        Task<ModuleResponse?> GetModuleWithLessonsAsync(int id);
        Task<IEnumerable<ModuleResponse>> GetModulesByCourseAsync(int courseId);
        Task<ModuleResponse> CreateModuleAsync(CreateModuleRequest request);
        Task<ModuleResponse> UpdateModuleAsync(int id, UpdateModuleRequest request);
        Task<bool> DeleteModuleAsync(int id);
    }
}
