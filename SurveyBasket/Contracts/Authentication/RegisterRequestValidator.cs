using SurveyBasket.Contracts.Constants;

namespace SurveyBasket.Contracts.Authentication;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(r => r.Email)
            .NotEmpty()
            .WithMessage("{PropertyName} is required")
            .Length(3,100)
            .WithMessage("{PropertyName} Length must be between 3 and 100 characters");

        RuleFor(r => r.Password)
            .NotEmpty()
            .WithMessage("{PropertyName} is required")
            .Length(3, 100)
            .WithMessage("{PropertyName} Length must be between 3 and 100 characters")
            .Matches(RegexPatterns.Password)
            .WithMessage("{PropertyName} should be at least 8 characters and contains at least 1 uppercase letter, 1 lowercase letter, 1 digit, and 1 special character");
            

        RuleFor(r => r.FirstName)
            .NotEmpty()
            .WithMessage("{PropertyName} is required")
            .Length(3, 100)
            .WithMessage("{PropertyName} Length must be between 3 and 100 characters");

        RuleFor(r => r.LastName)
            .NotEmpty()
            .WithMessage("{PropertyName} is required")
            .Length(3, 100)
            .WithMessage("{PropertyName} Length must be between 3 and 100 characters");
    }
}
