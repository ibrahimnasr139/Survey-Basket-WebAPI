namespace SurveyBasketApi.Contract.AuthenticationDTO
{
    public class ResetPasswordRequestValidator : AbstractValidator<ResetPasswordRequest>
    {
        public ResetPasswordRequestValidator()
        {
            RuleFor(rp => rp.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(rp => rp.Code)
                .NotEmpty();

            RuleFor(rp => rp.NewPassword)
               .NotEmpty()
               .Matches("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[@$!%*?&])[A-Za-z\\d@$!%*?&]{8,}$")
               .WithMessage("Password Should be at least 8 digits and should contains LowerCase and UpperCase, NonAlphanumeric");
        }
    }
}
