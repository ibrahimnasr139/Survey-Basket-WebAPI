namespace SurveyBasketApi.Contract.UserProfileDTO
{
    public class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
    {
        public UpdateProfileRequestValidator()
        {
            RuleFor(up => up.FirstName)
                .NotEmpty()
                .Length(3, 100);

            RuleFor(up => up.LastName)
               .NotEmpty()
               .Length(3, 100);
        }
    }
}
