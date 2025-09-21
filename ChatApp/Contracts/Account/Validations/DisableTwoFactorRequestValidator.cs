using ChatApp.Contracts.Account.Requests;
using FluentValidation;

namespace ChatApp.Contracts.Account.Validations
{
    public class DisableTwoFactorRequestValidator : AbstractValidator<DisableTwoFactorRequest>
    {
        public DisableTwoFactorRequestValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty()
                .NotNull()
                .Length(6);

        }
    }



}
