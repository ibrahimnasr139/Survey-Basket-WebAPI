namespace SurveyBasketApi.Contract.Polls
{
    public class PollRequestValidator : AbstractValidator<PollRequest>
    {
        public PollRequestValidator()
        {
            RuleFor(pr => pr.Title)
                .NotEmpty()
                .Length(3, 100);

            RuleFor(pr => pr.Summary)
                .NotEmpty()
                .Length(3, 1500);

            RuleFor(pr => pr.StartsAt)
                .NotEmpty()
                .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today));

            RuleFor(pr => pr.EndsAt)
                .NotEmpty();

            RuleFor(x => x)
                .Must(HasValidDate)
                .WithName(nameof(PollRequest.EndsAt))
                .WithMessage("{PropertyName} Should be Gerater than or equal StartAt");
        }
        private bool HasValidDate(PollRequest pollRequest)
        {
            return pollRequest.EndsAt >= pollRequest.StartsAt;
        }
    }
}
