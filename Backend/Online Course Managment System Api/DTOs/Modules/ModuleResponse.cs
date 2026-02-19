namespace Online_Course_Managment_System_Api.DTOs.Modules
{
    public class ModuleResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public int CourseId { get; set; }
    }
}
