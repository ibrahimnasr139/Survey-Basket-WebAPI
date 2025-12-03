namespace SurveyBasketApi.Contract.RolesDTO
{
    public class RoleRequestValidator : AbstractValidator<RoleRequest>
    {
        public RoleRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Role name is required.")
                .Length(3, 256).WithMessage("Role name must be between 3 and 100 characters.");

            RuleFor(x => x.Permissions)
                .NotNull()
                .NotEmpty().WithMessage("At least one permission is required.");

            RuleFor(x => x.Permissions)
                .Must(x => x.Distinct().Count() == x.Count())
                .WithMessage("Permissions must be unique.")
                .When(x => x.Permissions != null);
        }
    }
}
    