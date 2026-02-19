using FluentValidation;
using Online_Course_Managment_System_Api.DTOs.Enrollments;

namespace Online_Course_Managment_System_Api.Validators
{
    public class UpdateEnrollmentRequestValidator : AbstractValidator<UpdateEnrollmentRequest>
    {
        public UpdateEnrollmentRequestValidator()
        {
            RuleFor(x => x.PaymentsStatus)
                .NotNull().WithMessage("Payment status is required");
        }
    }
}
