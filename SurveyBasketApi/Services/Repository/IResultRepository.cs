using SurveyBasketApi.Contract.ResultDTO.PollVoteDTO;
using SurveyBasketApi.Contract.ResultDTO.VotePerDayDTO;
using SurveyBasketApi.Contract.ResultDTO.VotePerQADTO;

namespace SurveyBasketApi.Services.Repository
{
    public interface IResultRepository
    {
        public Task<OneOf<PollVoteResponce, Error>> GetPollVoteResultAsync(int pollId);
        public Task<OneOf<IEnumerable<VotesPerDayResponce>, Error>> GetVotesPerDayAsync(int pollId);
        public Task<OneOf<IEnumerable<VotePerQuestionResponce>, Error>> GetVotesPerQuestionAsync(int pollId);
    }
}
