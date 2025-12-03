using SurveyBasketApi.Contract.Common;
namespace SurveyBasketApi.Services.Repository
{
    public interface IQuestionRepository : IRepository<Question>
    {
        public Task<OneOf<PaginatedList<Question>, Error>> GetQuestionsByPollIdAsync(int pollId, RequestFilters filters);
        public Task<OneOf<Question,Error>> GetQuestionByIdAsync(int pollId , int questionId);
        public Task<OneOf<List<QuestionResponce>,Error>> GetAllQuestionAvailableAsync(int pollId ,string UserId);
        public Task<OneOf<Question, Error>> AddQuestionAsync(int pollId , QuestionRequest request);
        public Task<OneOf<bool,Error>> UpdateAsync(int pollId , int questionId , QuestionRequest request);
        public Task<OneOf<bool,Error>> ToggleStatusAsync(int pollId , int questionId);
    }
}
