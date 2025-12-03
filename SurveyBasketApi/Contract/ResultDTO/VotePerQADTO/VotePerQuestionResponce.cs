namespace SurveyBasketApi.Contract.ResultDTO.VotePerQADTO
{
    public class VotePerQuestionResponce
    {
        public string Question { get; set; }
        public IEnumerable<VotePerAnswerResponce> SelectedAnswer { get; set; }
    }
}
