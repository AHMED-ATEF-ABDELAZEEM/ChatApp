using ChatApp.Contracts.Auth.Requests;
using FluentValidation;

namespace ChatApp.Contracts.Auth.Validations
{
    public class ConfirmEmailRequestValidator : AbstractValidator<ConfirmEmailRequest>
    {
        public ConfirmEmailRequestValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty();

            RuleFor(x => x.Code)
                .NotEmpty();

        }
    }



}
