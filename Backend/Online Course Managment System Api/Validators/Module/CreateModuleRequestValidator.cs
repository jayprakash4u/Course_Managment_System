using FluentValidation;
using Online_Course_Managment_System_Api.DTOs.Modules;

namespace Online_Course_Managment_System_Api.Validators
{
    public class CreateModuleRequestValidator : AbstractValidator<CreateModuleRequest>
    {
        public CreateModuleRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .MaximumLength(200).WithMessage("Title cannot exceed 200 characters");

            RuleFor(x => x.CourseId)
                .GreaterThan(0).WithMessage("Invalid CourseId");
        }
    }
}
