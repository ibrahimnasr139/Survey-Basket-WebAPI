namespace SurveyBasketApi.Models
{
    public class Question : AuditableEntity
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public int PollId { get; set; }
        public Poll Poll { get; set; }

        public ApplicationUser CreatedBy { get; set; }
        public ApplicationUser UpdatedBy { get; set; }
        
        public ICollection<Answer> Answers { get; set; } = new List<Answer>();

        public ICollection<VoteAnswer> VoteAnswers { get; set; } = new List<VoteAnswer>();
    }
}
