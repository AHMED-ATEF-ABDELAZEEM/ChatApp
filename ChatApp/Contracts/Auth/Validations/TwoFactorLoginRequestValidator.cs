using ChatApp.Contracts.Account.Requests;
using FluentValidation;

namespace ChatApp.Contracts.Auth.Validations
{
    public class TwoFactorLoginRequestValidator : AbstractValidator<TwoFactorLoginRequest>
    {
        public TwoFactorLoginRequestValidator()
        {
            RuleFor(x => x.SessionId)
                .NotEmpty()
                .NotNull();


            RuleFor(x => x.Code)
                .NotEmpty()
                .NotNull()
                .Length(6);
        }
    }



}
