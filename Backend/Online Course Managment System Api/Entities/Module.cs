namespace Online_Course_Managment_System_Api.Entities
{
    public class Module
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; }
        public Course? Course { get; set; }
        public ICollection<Lesson>? Lessons { get; set; } = new List<Lesson>();
    }
}
