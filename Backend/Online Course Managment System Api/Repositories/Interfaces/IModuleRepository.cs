using Online_Course_Managment_System_Api.Entities;

namespace Online_Course_Managment_System_Api.Repositories.Interfaces
{
    public interface IModuleRepository
    {
        Task<IEnumerable<Module>> GetAllModulesAsync();
        Task<Module?> GetModuleByIdAsync(int id);
        Task<Module?> GetModuleWithLessonsAsync(int id);
        Task<IEnumerable<Module>> GetModulesByCourseAsync(int courseId);
        Task<Module> CreateModuleAsync(Module module);
        Task<Module> UpdateModuleAsync(Module module);
        Task<bool> DeleteModuleAsync(int id);
    }
}
