using AutoMapper;
using Online_Course_Managment_System_Api.DTOs.Courses;
using Online_Course_Managment_System_Api.DTOs.Enrollments;
using Online_Course_Managment_System_Api.DTOs.Lessons;
using Online_Course_Managment_System_Api.DTOs.Modules;
using Online_Course_Managment_System_Api.DTOs.Users;
using Online_Course_Managment_System_Api.Entities;

namespace Online_Course_Managment_System_Api.Mapper
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            //=========uSER MAPPING==================

            //Entity-> Response(Read)
            CreateMap<User, UserResponse>();

            //Request -> Entity(Create)
            CreateMap<CreateUserRequest, User>()
    .ForMember(dest => dest.PasswordHash,
        opt => opt.MapFrom(src => BCrypt.Net.BCrypt.HashPassword(src.Password)));

            //Request -> Entity(Update)
            CreateMap<UpdateUserRequest, User>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            //==============COURSE MAPPING==========
            //Entity -> Response
            CreateMap<Course, CourseResponse>();


            //Request -> Entity(Create)
            CreateMap<CreateCourseRequest, Entities.Course>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember<User>(dest => dest.Instructor, opt => opt.Ignore())
                .ForMember(dest => dest.Modules, opt => opt.Ignore())
                .ForMember(dest => dest.Enrollments, opt => opt.Ignore());

            //Request -> Entity(update)
            CreateMap<UpdateCourseRequest, Entities.Course>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.InstructorId, opt => opt.Ignore())
                .ForMember<User>(dest => dest.Instructor, opt => opt.Ignore())
                .ForMember(dest => dest.Modules, opt => opt.Ignore())
                .ForMember(dest => dest.Enrollments, opt => opt.Ignore());

            //=========MODULE MAPPINGS=========================
            //Entity -> Response
            CreateMap<Module, ModuleResponse>();

            //Request -> Entity(Create)
            CreateMap<CreateModuleRequest, Module>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Course, opt => opt.Ignore())
                .ForMember(dest => dest.Lessons, opt => opt.Ignore());

            //Request -> Entity(Update)
            CreateMap<UpdateModuleRequest, Module>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CourseId, opt => opt.Ignore())
                .ForMember(dest => dest.Course, opt => opt.Ignore())
                .ForMember(dest => dest.Lessons, opt => opt.Ignore());


            //==============LESSON MAPPINGS========================
            //Entity -> Response
            CreateMap<Lesson, LessonResponse>();


            //Request -> Entity(Create)
            CreateMap<CreateLessonRequest, Lesson>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Module, opt => opt.Ignore());

            //Request -> Entity(Update)
            CreateMap<UpdateLessonRequest, Lesson>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.ModuleId, opt => opt.Ignore())
                .ForMember(dest => dest.Module, opt => opt.Ignore());

            //================ENROLLMENT MAPPINGS=======================
            //Entity -> Response
            CreateMap<Enrollment, EnrollmentResponse>();

            //Request -> Entity(create)
            CreateMap<CreateEnrollmentRequest, Enrollment>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.EnrolledAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.PaymentsStatus, opt => opt.MapFrom(_ => false))
                .ForMember(dest => dest.Students, opt => opt.Ignore())
                .ForMember(dest => dest.Course, opt => opt.Ignore());


            //Request -> Entity(update)
            CreateMap<UpdateEnrollmentRequest, Enrollment>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.StudentId, opt => opt.Ignore())
                .ForMember(dest => dest.CourseId, opt => opt.Ignore())
                .ForMember(dest => dest.EnrolledAt, opt => opt.Ignore())
                .ForMember(dest => dest.Students, opt => opt.Ignore())
                .ForMember(dest => dest.Course, opt => opt.Ignore());

              

        }
    }
}
