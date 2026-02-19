using FluentValidation;
using Online_Course_Managment_System_Api.DTOs.Courses;

namespace Online_Course_Managment_System_Api.Validators
{
    public class CreateCourseRequestValidator : AbstractValidator<CreateCourseRequest>
    {
        public CreateCourseRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .MaximumLength(200).WithMessage("Title cannot exceed 200 characters");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required")
                .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Price must be greater than or equal to 0");

            RuleFor(x => x.Level)
                .NotEmpty().WithMessage("Level is required")
                .Must(level => level == "Beginner" || level == "Intermediate" || level == "Advanced")
                .WithMessage("Level must be Beginner, Intermediate, or Advanced");

            RuleFor(x => x.InstructorId)
                .GreaterThan(0).WithMessage("Invalid InstructorId");
        }
    }
}
