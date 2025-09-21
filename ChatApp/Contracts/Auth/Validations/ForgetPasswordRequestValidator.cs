using ChatApp.Contracts.Auth.Requests;
using FluentValidation;

namespace ChatApp.Contracts.Auth.Validations
{
    public class ForgetPasswordRequestValidator : AbstractValidator<ForgetPasswordRequest>
    {
        public ForgetPasswordRequestValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

        }
    }



}
