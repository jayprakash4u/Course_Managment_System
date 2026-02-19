namespace Online_Course_Managment_System_Api.DTOs.Courses
{
    public class UpdateCourseRequest
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public string Level { get; set; } = null!;
    }
}
