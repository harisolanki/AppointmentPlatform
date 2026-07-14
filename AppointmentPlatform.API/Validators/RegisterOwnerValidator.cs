using AppointmentPlatform.API.DTOs.Auth.Requests;
using FluentValidation;

namespace AppointmentPlatform.API.Validators
{
    public class RegisterOwnerValidator : AbstractValidator<RegisterOwnerRequest>
    {
        public RegisterOwnerValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First Name is required.")
                .MaximumLength(100);

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last Name is required.")
                .MaximumLength(100);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .WithMessage("Invalid email address.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .MinimumLength(10);

            RuleFor(x => x.OrganizationName)
                .NotEmpty();

            RuleFor(x => x.BusinessType)
                .NotEmpty();

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(6);

            RuleFor(x => x.ConfirmPassword)
                .Equal(x => x.Password)
                .WithMessage("Passwords do not match.");
        }
    }
}