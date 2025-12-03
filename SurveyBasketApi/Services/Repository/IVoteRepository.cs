namespace SurveyBasketApi.Services.Repository
{
    public interface IVoteRepository
    {
        public Task<OneOf<bool,Error>> AddAsync(int pollId , string userId , VoteRequest voteRequest);
    }
}
