using FluentValidation;
using Online_Course_Managment_System_Api.DTOs.Lessons;

namespace Online_Course_Managment_System_Api.Validators
{
    public class CreateLessonRequestValidator : AbstractValidator<CreateLessonRequest>
    {
        public CreateLessonRequestValidator()
        {
            RuleFor(x => x.VideoUrl)
                .NotEmpty().WithMessage("VideoUrl is required")
                .MaximumLength(500).WithMessage("VideoUrl cannot exceed 500 characters");

            RuleFor(x => x.DurationMinutes)
                .GreaterThan(0).WithMessage("Duration must be greater than 0");

            RuleFor(x => x.ModuleId)
                .GreaterThan(0).WithMessage("Invalid ModuleId");
        }
    }
}
