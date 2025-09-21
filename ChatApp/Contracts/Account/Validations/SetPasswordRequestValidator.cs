using ChatApp.Consts;
using ChatApp.Contracts.Account.Requests;
using FluentValidation;

namespace ChatApp.Contracts.Account.Validations
{
    public class SetPasswordRequestValidator : AbstractValidator<SetPasswordRequest>
    {
        public SetPasswordRequestValidator()
        {
            RuleFor(x => x.Password)
                .NotEmpty()
                .Matches(PasswordRules.PasswordPattern)
                .WithMessage(PasswordRules.PasswordErrorMessage);

        }
    }
}
