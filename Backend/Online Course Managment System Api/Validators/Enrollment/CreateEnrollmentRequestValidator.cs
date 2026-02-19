using FluentValidation;
using Online_Course_Managment_System_Api.DTOs.Enrollments;

namespace Online_Course_Managment_System_Api.Validators
{
    public class CreateEnrollmentRequestValidator : AbstractValidator<CreateEnrollmentRequest>
    {
        public CreateEnrollmentRequestValidator()
        {
            RuleFor(x => x.StudentId)
                .GreaterThan(0).WithMessage("Invalid StudentId");

            RuleFor(x => x.CourseId)
                .GreaterThan(0).WithMessage("Invalid CourseId");
        }
    }
}
