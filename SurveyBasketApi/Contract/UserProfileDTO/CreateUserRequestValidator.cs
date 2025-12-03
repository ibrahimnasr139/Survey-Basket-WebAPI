namespace SurveyBasketApi.Contract.UserProfileDTO
{
    public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
    {
        public CreateUserRequestValidator()
        {
            RuleFor(u => u.FirstName)
                .NotNull()
                .Length(3, 100);

            RuleFor(u => u.LastName)
                .NotNull()
                .Length(3, 100);

            RuleFor(u => u.Email)
                .NotNull()
                .EmailAddress();

            RuleFor(u => u.Password)
                .NotEmpty()
                .Matches("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[@$!%*?&])[A-Za-z\\d@$!%*?&]{8,}$")
                .WithMessage("Password Should be at least 8 digits and should contains LowerCase and UpperCase, NonAlphanumeric.");

            RuleFor(u => u.Roles)
                .NotEmpty()
                .NotNull();

            RuleFor(u => u.Roles)
                .Must(u => u.Distinct().Count() == u.Count())
                .WithMessage("Roles should not duplicated values.")
                .When(u => u.Roles != null);
        }  
    }
}
