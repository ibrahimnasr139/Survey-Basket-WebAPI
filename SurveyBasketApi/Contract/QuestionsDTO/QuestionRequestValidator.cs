namespace SurveyBasketApi.Contract.QuestionsDTO
{
    public class QuestionRequestValidator : AbstractValidator<QuestionRequest>
    {
        public QuestionRequestValidator()
        {
            RuleFor(q => q.Content).NotEmpty().WithMessage("Question content must not be empty.")
                .Length(3,500).WithMessage("Question content must exceed 3 and not exceed 500 characters.");

            RuleFor(q => q.Answers).NotNull().WithMessage("Answers list must not be null.");

            RuleFor(q => q.Answers).Must(q => q.Count >= 2)
                .WithMessage("There must be at least two possible answers.")
                .When(q => q.Answers != null);

            RuleFor(q => q.Answers).Must(q => q.Distinct().Count() == q.Count)
                .WithMessage("Answers must be unique.")
                .When(q => q.Answers != null);
        }
    }
}   