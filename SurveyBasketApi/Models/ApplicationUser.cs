namespace SurveyBasketApi.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public bool IsDisabled { get; set; } 

        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

        public ICollection<Poll> CreatedPolls { get; set; } = new List<Poll>();
        public ICollection<Poll> UpdatedPolls { get; set; } = new List<Poll>();

        public ICollection<Question> CreatedQuestions { get; set; } = new List<Question>();
        public ICollection<Question> UpdatedQuestions { get; set; } = new List<Question>();

        public ICollection<Answer> CreatedAnswers { get; set; } = new List<Answer>();
        public ICollection<Answer> UpdatedAnswers { get; set; } = new List<Answer>();

        public ICollection<Vote> Votes { get; set; } = new List<Vote>();
    }
}
