
using Hangfire;

namespace SurveyBasketApi.Services.ImplementRepository
{
    public class PollRepository : Repostiory<Poll> ,IPollRepository
    {
        private readonly AppDbContext context;
        private readonly IMapper _mapper;
        private readonly INotificationService _notificationService;

        public PollRepository(AppDbContext context , IMapper mapper , INotificationService notificationService) : base(context)
        {
            this.context = context;
            this._mapper = mapper;
            this._notificationService = notificationService;
        }
        public async Task<OneOf<Poll,Error>> AddPollAsync(Poll newpoll)
        {
            var result = context.polls.Any(p => p.Title == newpoll.Title);

            if (result)
                return PollErrors.PollTitleDuplicated;

            var entity = await context.polls.AddAsync(newpoll);
            return entity.Entity;
        }

        public async Task<OneOf<bool,Error>> UpdateAsync(int id, Poll poll)
        {
            var entity = await context.polls.FirstOrDefaultAsync(p => p.Id == id);
            if (entity is null)
                return PollErrors.PollNotFound;

            var result = await context.polls.AnyAsync(p => p.Title == poll.Title);
            if (result)
                return PollErrors.PollTitleDuplicated;

            entity.Title = poll.Title;
            entity.Summary = poll.Summary;
            entity.IsPublished = poll.IsPublished;
            entity.StartsAt = poll.StartsAt;
            entity.EndsAt = poll.EndsAt;
            return true; 
        }

        public async Task<OneOf<bool,Error>> TogglePublishStatusAsync(int id)
        {
            var entity = await context.polls.FirstOrDefaultAsync(p => p.Id == id);

            if (entity is null)
                return PollErrors.PollNotFound;

            entity.IsPublished = !entity.IsPublished;

            if (entity.IsPublished && entity.StartsAt == DateOnly.FromDateTime(DateTime.UtcNow))
                BackgroundJob.Enqueue(() => _notificationService.SendNewPollsNotification(entity.Id));

            return true;
        }

        public async Task<OneOf<List<PollResponce>>> AllPollPublishedAsync()
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Now);

            var polls = await context.polls
                .Where(p => p.IsPublished == true && (p.StartsAt <= today && p.EndsAt >= today))
                .ToListAsync();

            var pollResponce = _mapper.Map<List<PollResponce>>(polls);
            return pollResponce;
        }
    }
}
