using SurveyBasketApi.Models;

namespace SurveyBasketApi.Services.ImplementRepository
{
    public class VoteRepository : Repostiory<Vote>, IVoteRepository
    {
        private readonly AppDbContext context;
        private readonly IMapper _mapper;

        public VoteRepository(AppDbContext context,IMapper mapper) : base(context)
        {
            this.context = context;
            this._mapper = mapper;
        }

        public async Task<OneOf<bool,Error>> AddAsync(int pollId, string userId, VoteRequest voteRequest)
        {
            var userHasVote = await context.votes.AnyAsync(v => v.PollId == pollId && v.UserId == userId);
            if (userHasVote)
                return VoteErrors.AlreadyVoting;

            var today = DateOnly.FromDateTime(DateTime.Now);
            var pollIsExists = await context.polls
                .AnyAsync(p => p.Id == pollId && p.IsPublished == true && p.StartsAt <= today && p.EndsAt >= today);
            if (!pollIsExists)
                return PollErrors.PollNotPublished;

            var avaliableQuestions = await context.Questions
                    .Where(q => q.PollId == pollId && q.IsActive == true)
                    .Select(q => q.Id)
                    .ToListAsync();

            if (!voteRequest.Answers.Select(va => va.QuestionId).SequenceEqual(avaliableQuestions))
                return VoteErrors.InvalidQuestion;

            var Vote = new Vote
            {
                PollId = pollId,
                UserId = userId,
                voteAnswers = _mapper.Map<IEnumerable<VoteAnswer>>(voteRequest.Answers).ToList()
            };

            await context.votes.AddAsync(Vote);
            return true;
        }
    }
}
