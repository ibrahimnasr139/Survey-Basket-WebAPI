using Microsoft.Extensions.Caching.Hybrid;
using SurveyBasketApi.Contract.Common;
using System.Linq.Dynamic.Core;
namespace SurveyBasketApi.Services.ImplementRepository
{
    public class QuestionRepository : Repostiory<Question>, IQuestionRepository
    {
        private readonly AppDbContext context;
        private readonly IMapper _mapper;
        private readonly HybridCache _hybridCache;
        private const string _cachePrefix = "avaliableQuestions";
        public QuestionRepository(AppDbContext context , IMapper mapper , HybridCache hybridCache) : base(context)
        {
            this.context = context;
            this._mapper = mapper;
            this._hybridCache = hybridCache;
        }
        public async Task<OneOf<PaginatedList<Question>, Error>> GetQuestionsByPollIdAsync(int pollId, RequestFilters filters)
        {
            var pollExists = await context.polls.FirstOrDefaultAsync(p => p.Id == pollId);
            if (pollExists is null)
                return PollErrors.PollNotFound;

            var query = context.Questions
                .Include(a => a.Answers)
                .Where(p => p.PollId == pollId);

            if (!string.IsNullOrEmpty(filters.SearchValue))
                query = query.Where(q => q.Content.Contains(filters.SearchValue));

            if (!string.IsNullOrEmpty(filters.SortColumn))
                query = query.OrderBy($"{filters.SortColumn} {filters.SortDirections}");

            var Questions = await PaginatedList<Question>.CreateAsync(query, filters.PageNumber, filters.PageSize);

            await _hybridCache.RemoveAsync($"{_cachePrefix}-{pollId}");
            return Questions;
        }

        public async Task<OneOf<Question, Error>> GetQuestionByIdAsync(int pollId, int questionId)
        {
            var pollExsit = await GetAsync(pollId);
            if (pollExsit.IsT1)
                return pollExsit.AsT1;

            var questionExsit = await context.Questions.Include(a => a.Answers)
                                                       .FirstOrDefaultAsync(q => q.PollId == pollId && q.Id == questionId);
            if (questionExsit is null)
                return QuestionErrors.QuestionNotFound;

            await _hybridCache.RemoveAsync($"{_cachePrefix}-{pollId}");
            return questionExsit;
        }

        public async Task<OneOf<Question, Error>> AddQuestionAsync(int pollId, QuestionRequest request)
        {
            var isExistPoll = await context.polls.AnyAsync(p => p.Id == pollId);
            if (!isExistPoll)
                return PollErrors.PollNotFound;

            var isNotValidQuestion = await context.Questions.AnyAsync(q => q.Content == request.Content && q.PollId == pollId);
            if (isNotValidQuestion)
                return QuestionErrors.QuestionDuplicated;

            var question = _mapper.Map<Question>(request);

            question.PollId = pollId;

            await context.Questions.AddAsync(question);

            await _hybridCache.RemoveAsync($"{_cachePrefix}-{pollId}");
            return question;
        }

        public async Task<OneOf<bool, Error>> UpdateAsync(int pollId, int questionId, QuestionRequest request)
        {
            var isFoundQuestion = await context.Questions
                .Include(q => q.Answers)
                .FirstOrDefaultAsync(q => q.Id == questionId && q.PollId == pollId);

            if (isFoundQuestion is null)
                return QuestionErrors.QuestionNotFound;

            // Prevent duplicate content in same poll (excluding current question)
            var duplicate = await context.Questions
                .AnyAsync(q => q.PollId == pollId && q.Content == request.Content && q.Id != questionId);
            if (duplicate)
                return QuestionErrors.QuestionDuplicated;

            // Map simple properties
            isFoundQuestion.Content = request.Content;

            // Replace answers if provided in request
            if (request.Answers != null)
            {
                // Remove old answers from DbContext so they get deleted
                if (isFoundQuestion.Answers?.Any() == true)
                    context.Answers.RemoveRange(isFoundQuestion.Answers);

                isFoundQuestion.Answers = request.Answers
                    .Where(a => !string.IsNullOrWhiteSpace(a))
                    .Select(a => new Answer { Content = a.Trim(), IsActive = true })
                    .ToList();
            }

            await context.SaveChangesAsync();

            await _hybridCache.RemoveAsync($"{_cachePrefix}-{pollId}");
            return true;
        }   

        public async Task<OneOf<bool, Error>> ToggleStatusAsync(int pollId, int questionId)
        {
            var question = await GetQuestionByIdAsync(pollId , questionId);

            if (question.IsT1)
                return QuestionErrors.QuestionNotFound;

            question.AsT0.IsActive = !question.AsT0.IsActive;

            await _hybridCache.RemoveAsync($"{_cachePrefix}-{pollId}");
            return true;
        }

        public async Task<OneOf<List<QuestionResponce>, Error>> GetAllQuestionAvailableAsync(int pollId , string UserId)
        {
            var userHasVote = await context.votes.AnyAsync(v => v.PollId == pollId && v.UserId == UserId);
            if (userHasVote)
                return VoteErrors.AlreadyVoting;

            var today = DateOnly.FromDateTime(DateTime.Now);
            var pollIsExists = await context.polls
                .AnyAsync(p => p.Id == pollId && p.IsPublished == true && p.StartsAt <= today && p.EndsAt >= today);
            if (!pollIsExists)
                return PollErrors.PollNotFound;

            var cacheKey = $"{_cachePrefix}-{pollId}";

            var questions = await _hybridCache.GetOrCreateAsync<List<QuestionResponce>>(
                cacheKey,
                async cacheEntry => await context.Questions
                        .Where(q => q.PollId == pollId && q.IsActive == true)
                        .Include(q => q.Answers)
                        .Select(q => new QuestionResponce
                        {
                            Id = q.Id,
                            Content = q.Content,
                            Answers = q.Answers.Where(a => a.IsActive == true).Select(a => new AnswerResponce
                            {
                                Id = a.Id,
                                Content = a.Content,
                            })
                        }).ToListAsync()
            );

            return questions is null ? QuestionErrors.QuestionNotFound : questions;
        }
    }
}
