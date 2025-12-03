namespace SurveyBasketApi.Contract.AuthenticationDTO
{
    public class ResendConfirmationEmailRequestValidator : AbstractValidator<ResendConfirmationEmailRequest>
    {
        public ResendConfirmationEmailRequestValidator()
        {
            RuleFor(re => re.Email)
                .NotEmpty()
                .EmailAddress();
        }
    }
}
