namespace SurveyBasketApi.Models
{
    public class Poll : AuditableEntity
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public bool IsPublished { get; set; }
        public DateOnly StartsAt { get; set; }
        public DateOnly EndsAt { get; set; }

        public ApplicationUser CreatedBy { get; set; }
        public ApplicationUser UpdatedBy { get; set; }

        public ICollection<Question> Questions { get; set; } = new List<Question>();

        public ICollection<Vote> votes { get; set; } = new List<Vote>();
    }
}
