namespace SurveyBasketApi.Contract.UserProfileDTO
{
    public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
    {
        public ChangePasswordRequestValidator()
        {
            RuleFor(cp => cp.CurrentPassword)
                .NotEmpty();

            RuleFor(cp => cp.NewPassword)
               .NotEmpty()
               .Matches("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[@$!%*?&])[A-Za-z\\d@$!%*?&]{8,}$")
               .WithMessage("Password Should be at least 8 digits and should contains LowerCase and UpperCase, NonAlphanumeric.")
               .NotEqual(cp => cp.CurrentPassword)
               .WithMessage("New Password Cannot be Smae as Current Password.");
        }   
    }
}
