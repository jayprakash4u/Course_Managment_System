namespace Online_Course_Managment_System_Api.DTOs.Enrollments
{
    public class EnrollmentResponse
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public bool PaymentsStatus { get; set; }
        public DateTime EnrolledAt { get; set; }
    }
}
