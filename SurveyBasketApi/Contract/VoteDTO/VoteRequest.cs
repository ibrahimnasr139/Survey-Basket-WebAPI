namespace SurveyBasketApi.Contract.VoteDTO
{
    public class VoteRequest
    {
        public IEnumerable<VoteAnswerRequest> Answers { get; set; }
    }
}
