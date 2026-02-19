namespace Online_Course_Managment_System_Api.DTOs.Lessons
{
    public class UpdateLessonRequest
    {
        public string VideoUrl { get; set; } = null!;
        public int DurationMinutes { get; set; }
    }
}
