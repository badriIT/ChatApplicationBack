using Ai_saas_StartUp.Modules.Auth.dtos.Request;
using Ai_saas_StartUp.Modules.Auth.Dtos.Request;
using FluentValidation;

namespace Ai_saas_StartUp.Modules.Auth.validators
{
    public class AuthValidator : AbstractValidator<RegisterDto>
    {
        public AuthValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required")
                .MinimumLength(3).WithMessage("Name must be at least 3 characters long")
                .MaximumLength(50).WithMessage("Name must be at most 50 characters long");
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format");
            RuleFor(x => x.Password)
      .NotEmpty().WithMessage("Password is required")
      .MinimumLength(8).WithMessage("Password must be at least 8 characters long")
      .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter")
      .Matches(@"[0-9]").WithMessage("Password must contain at least one number")
      .Matches(@"[\W_]").WithMessage("Password must contain at least one special character");

            ;
        }

    }



    public class AuthValidatorForLogin : AbstractValidator<LoginDto>
    {
        public AuthValidatorForLogin()
        {
           
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format");
            RuleFor(x => x.Password)
      .NotEmpty().WithMessage("Password is required")
      .MinimumLength(8).WithMessage("Password must be at least 8 characters long")
      .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter")
      .Matches(@"[0-9]").WithMessage("Password must contain at least one number")
      .Matches(@"[\W_]").WithMessage("Password must contain at least one special character");

            ;
        }

    }
}
