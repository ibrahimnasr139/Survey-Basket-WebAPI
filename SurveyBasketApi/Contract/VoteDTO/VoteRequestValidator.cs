namespace SurveyBasketApi.Contract.VoteDTO
{
    public class VoteRequestValidator : AbstractValidator<VoteRequest>
    {
        public VoteRequestValidator()
        {
            RuleFor(v => v.Answers)
                .NotEmpty();

            RuleForEach(v => v.Answers)
                .SetInheritanceValidator(v => v.Add(new VoteAnswerRequestValidator()));
        }
    }
}
