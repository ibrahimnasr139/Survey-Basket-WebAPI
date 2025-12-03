namespace SurveyBasketApi.Contract.UserProfileDTO
{
    public class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
    {
        public UpdateUserRequestValidator()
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
