namespace SurveyBasketApi.Contract.QuestionsDTO
{
    public class QuestionResponce
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public IEnumerable<AnswerResponce> Answers { get; set; }
    }
}