namespace Online_Course_Managment_System_Api.Entities
{
    public class Enrollment
    {
        public int Id { get; set; }
        public DateTime EnrolledAt { get; set; }
        public bool PaymentsStatus { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public User? Students { get; set; }
        public Course? Course { get; set; }
    }
}
