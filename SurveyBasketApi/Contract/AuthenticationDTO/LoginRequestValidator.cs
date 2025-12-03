namespace SurveyBasketApi.Contract.Authentication
{
    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(lr => lr.Email)
                .EmailAddress()
                .NotEmpty();

            RuleFor(lr => lr.Password)
                .NotEmpty();
        }
    }
}
