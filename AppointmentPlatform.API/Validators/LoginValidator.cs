using AppointmentPlatform.API.DTOs.Auth.Requests;
using FluentValidation;

namespace AppointmentPlatform.API.Validators
{
    public class LoginValidator : AbstractValidator<LoginRequest>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Password)
                .NotEmpty();
        }
    }
}