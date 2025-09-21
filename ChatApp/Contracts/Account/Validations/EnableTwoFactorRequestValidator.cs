using ChatApp.Contracts.Account.Requests;
using FluentValidation;

namespace ChatApp.Contracts.Account.Validations
{
    public class EnableTwoFactorRequestValidator : AbstractValidator<EnableTwoFactorRequest>
    {
        public EnableTwoFactorRequestValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty()
                .NotNull()
                .Length(6);
        }
    }
}
