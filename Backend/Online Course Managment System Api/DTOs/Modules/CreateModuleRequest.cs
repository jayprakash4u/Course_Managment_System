namespace Online_Course_Managment_System_Api.DTOs.Modules
{
    public class CreateModuleRequest
    {
        public string Title { get; set; } = null!;
        public int CourseId { get; set; }
    }
}
