namespace Online_Course_Managment_System_Api.DTOs.Courses
{
    public class CourseResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public string Level { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public int InstructorId { get; set; }
    }
}
