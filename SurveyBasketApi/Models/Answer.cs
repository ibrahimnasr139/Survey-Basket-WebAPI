namespace SurveyBasketApi.Models
{
    public class Answer : AuditableEntity
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public int QuestionId { get; set; }
        public Question Question { get; set; }

        public ApplicationUser CreatedBy { get; set; }
        public ApplicationUser UpdatedBy { get; set; }

        public ICollection<VoteAnswer> VoteAnswers { get; set; } = new List<VoteAnswer>();
    }
}
