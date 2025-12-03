namespace SurveyBasketApi.Models
{
    public class Vote
    {
        public int Id { get; set; }
        public DateTime SubmittedOn { get; set; } = DateTime.UtcNow;

        public int PollId { get; set; }
        public Poll Poll { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public List<VoteAnswer> voteAnswers { get; set; } = new List<VoteAnswer>();
    }
}
