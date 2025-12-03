namespace SurveyBasketApi.Contract.AuthenticationDTO
{
    public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterRequestValidator()
        {
            RuleFor(R => R.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(R => R.Password)
                .NotEmpty()
                .Matches("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[@$!%*?&])[A-Za-z\\d@$!%*?&]{8,}$")
                .WithMessage("Password Should be at least 8 digits and should contains LowerCase and UpperCase, NonAlphanumeric");
            
            RuleFor(R => R.FirstName)
                .NotEmpty()
                .Length(3,100);

            RuleFor(R => R.LastName)
                .NotEmpty()
                .Length(3, 100);
        }
    }
}
