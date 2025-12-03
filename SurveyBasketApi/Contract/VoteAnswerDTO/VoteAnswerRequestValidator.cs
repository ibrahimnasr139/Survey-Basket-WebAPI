namespace SurveyBasketApi.Contract.VoteAnswerDTO
{
    public class VoteAnswerRequestValidator : AbstractValidator<VoteAnswerRequest>
    {
        public VoteAnswerRequestValidator()
        {
            RuleFor(va => va.QuestionId)
                .GreaterThan(0);

            RuleFor(va => va.AnswerId)
                .GreaterThan(0);
        }
    }
}
