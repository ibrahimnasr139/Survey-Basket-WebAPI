namespace SurveyBasketApi.Contract.ResultDTO.PollVoteDTO
{
    public class PollVoteResponce
    {
        public string Title { get; set; }
        public IEnumerable<PollVoteUserResponce> Votes { get; set; }
    }
}
