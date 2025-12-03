namespace SurveyBasketApi.Contract.AuthenticationDTO
{
    public class ConfirmEmailRequestValidator : AbstractValidator<ConfirmEmailRequest>
    {
        public ConfirmEmailRequestValidator()
        {
            RuleFor(ce => ce.UserId)
                .NotEmpty();

            RuleFor(ce => ce.Code)
                .NotEmpty();
        }
    }
}
