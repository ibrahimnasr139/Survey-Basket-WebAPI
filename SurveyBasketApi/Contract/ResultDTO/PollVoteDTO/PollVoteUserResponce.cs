namespace SurveyBasketApi.Contract.ResultDTO.PollVoteDTO
{
    public class PollVoteUserResponce
    {
        public string VoterName { get; set; }
        public DateTime VoteDate { get; set; }
        public IEnumerable<PollVoteAnswerResponce> SelectedAnswer { get; set; }
    }
}
