namespace SurveyBasketApi.Contract.Authentication
{
    public class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequest>
    {
        public RefreshTokenRequestValidator()
        {
            RuleFor(rt => rt.Token)
                .NotEmpty();

            RuleFor(rt => rt.RefreshToken)
                .NotEmpty();
        }
    }
}
