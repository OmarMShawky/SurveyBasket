namespace SurveyBasket.Contracts.Authentication;

public class ConfirmEmailRequestValidator : AbstractValidator<ConfirmEmailRequest>
{
    public ConfirmEmailRequestValidator()
    {
        RuleFor(l => l.UserId)
            .NotEmpty();

        RuleFor(l => l.Code)
            .NotEmpty();
    }
}
