using AutoMapper;
using Online_Course_Managment_System_Api.DTOs.Modules;
using Online_Course_Managment_System_Api.Entities;
using Online_Course_Managment_System_Api.Repositories.Interfaces;
using Online_Course_Managment_System_Api.Services.Interfaces;

namespace Online_Course_Managment_System_Api.Services.Implementations
{
    public class ModuleService : IModuleService
    {
        private readonly IModuleRepository _moduleRepository;
        private readonly IMapper _mapper;

        public ModuleService(IModuleRepository moduleRepository ,IMapper mapper)
        {
            _moduleRepository = moduleRepository;
            _mapper = mapper;
        }
        public async Task<ModuleResponse> CreateModuleAsync(CreateModuleRequest request)
        {
            var module = _mapper.Map<Module>(request);
            var createModule = await _moduleRepository.CreateModuleAsync(module);
            return _mapper.Map<ModuleResponse>(createModule);
        }

        public async Task<bool> DeleteModuleAsync(int id)
        {
            return await _moduleRepository.DeleteModuleAsync(id);
        }

        public async Task<IEnumerable<ModuleResponse>> GetAllModulesAsync()
        {
            var modules = await _moduleRepository.GetAllModulesAsync();
            return _mapper.Map<IEnumerable<ModuleResponse>>(modules);
        }

        public async  Task<ModuleResponse?> GetModuleByIdAsync(int id)
        {
           var module=await _moduleRepository.GetModuleByIdAsync(id);
            if (module == null)
                return null;
            return _mapper.Map<ModuleResponse>(module);
        }

        public async Task<IEnumerable<ModuleResponse>> GetModulesByCourseAsync(int courseId)
        {
            var modules=await _moduleRepository.GetModulesByCourseAsync(courseId);
            return _mapper.Map <IEnumerable<ModuleResponse>>(modules);
        }

        public async Task<ModuleResponse?> GetModuleWithLessonsAsync(int id)
        {
           var module=await _moduleRepository.GetModuleWithLessonsAsync(id);
            if (module == null)
                return null;
            return _mapper.Map<ModuleResponse>(module);

        }

        public async Task<ModuleResponse> UpdateModuleAsync(int id, UpdateModuleRequest request)
        {
           var module= await _moduleRepository.GetModuleByIdAsync(id);
            if (module == null)
                throw new KeyNotFoundException($"Module with ID {id} not found");
            _mapper.Map(request, module);
            var updateModule = await _moduleRepository.UpdateModuleAsync(module);
            return _mapper.Map<ModuleResponse>(updateModule);
        }
    }
}
