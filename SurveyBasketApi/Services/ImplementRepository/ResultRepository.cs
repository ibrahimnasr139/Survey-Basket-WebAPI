using SurveyBasketApi.Contract.ResultDTO.PollVoteDTO;
using SurveyBasketApi.Contract.ResultDTO.VotePerDayDTO;
using SurveyBasketApi.Contract.ResultDTO.VotePerQADTO;
using SurveyBasketApi.Models;

namespace SurveyBasketApi.Services.ImplementRepository
{
    public class ResultRepository : Repostiory<Vote>, IResultRepository
    {
        private readonly AppDbContext context;
        public ResultRepository(AppDbContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<OneOf<PollVoteResponce, Error>> GetPollVoteResultAsync(int pollId)
        {
            var pollVoteResponce = await context.polls
                .Where(p => p.Id == pollId && p.IsPublished == true)
                .Select(p => new PollVoteResponce
                {
                    Title = p.Title,
                    Votes = p.votes.Select(v => new PollVoteUserResponce
                    {
                        VoterName = v.User.FirstName + " " + v.User.LastName,
                        VoteDate = v.SubmittedOn,
                        SelectedAnswer = v.voteAnswers.Select(va => new PollVoteAnswerResponce
                        {
                            Question = va.Question.Content,
                            Answer = va.Answer.Content,
                        }).ToList()
                    }).ToList()
                }).FirstOrDefaultAsync();

            return pollVoteResponce is null ? PollErrors.PollNotFound : pollVoteResponce;
        }

        public async Task<OneOf<IEnumerable<VotesPerDayResponce>, Error>> GetVotesPerDayAsync(int pollId)
        {
            var pollIsExsit = await context.polls.AnyAsync(p => p.Id == pollId);
            if (!pollIsExsit)
                return PollErrors.PollNotFound;

            var votesPerDay = await context.votes
                .Where(v => v.PollId == pollId)
                .GroupBy(v => new { Date = DateOnly.FromDateTime(v.SubmittedOn) })
                .Select(g => new VotesPerDayResponce
                {
                    VotesCount = g.Count(),
                    Date = g.Key.Date
                }).ToListAsync();

            return votesPerDay;
        }

        public async Task<OneOf<IEnumerable<VotePerQuestionResponce>, Error>> GetVotesPerQuestionAsync(int pollId)
        {
            var pollIsExsit = await context.polls.AnyAsync(p => p.Id == pollId);
            if (!pollIsExsit)
                return PollErrors.PollNotFound;

            var votePerQuestion = await context.voteAnswers
                .Where(va => va.Vote.PollId == pollId)
                .Select(va => new VotePerQuestionResponce
                {
                    Question = va.Question.Content,
                    SelectedAnswer = va.Question.VoteAnswers
                        .GroupBy(v => new { AnswerId = v.AnswerId, AnswerContent = v.Answer.Content })
                        .Select(g => new VotePerAnswerResponce
                        {
                            Answer = g.Key.AnswerContent,
                            Count = g.Count()
                        }).ToList()
                }).ToListAsync();

            return votePerQuestion;
        }
    }
}
