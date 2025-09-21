using ChatApp.Contracts.Auth.Requests;
using FluentValidation;

namespace ChatApp.Contracts.Auth.Validations
{
    public class ResendConfirmationEmailRequestValidator : AbstractValidator<ResendConfirmationEmailRequest>
    {
        public ResendConfirmationEmailRequestValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

        }
    }
}
