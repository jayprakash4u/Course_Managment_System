namespace Online_Course_Managment_System_Api.DTOs.Lessons
{
    public class LessonResponse
    {
        public int Id { get; set; }
        public string VideoUrl { get; set; } = null!;
        public int DurationMinutes { get; set; }
        public int ModuleId { get; set; }
    }
}
