using System.Collections.ObjectModel;

namespace SurveyBasketApi.Models
{
    public class VoteAnswer
    {
        public int Id { get; set; }

        public int QuestionId { get; set; }
        public Question Question { get; set; }

        public int AnswerId { get; set; }
        public Answer Answer { get; set; }
        
        public int VoteId { get; set; }
        public Vote Vote { get; set; }
    }
}
