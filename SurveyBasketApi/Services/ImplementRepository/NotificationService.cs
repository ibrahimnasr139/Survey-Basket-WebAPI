
using Microsoft.AspNetCore.Identity.UI.Services;
using SurveyBasketApi.Helpers;

namespace SurveyBasketApi.Services.ImplementRepository
{
    public class NotificationService : INotificationService
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IEmailSender _emailSender;

        public NotificationService(AppDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IEmailSender emailSender)
        {
            this._context = context;
            this._userManager = userManager;
            this._httpContextAccessor = httpContextAccessor;
            this._emailSender = emailSender;
        }

        public async Task SendNewPollsNotification(int? pollId)
        {
            IEnumerable<Poll> polls = new List<Poll>();

            if (pollId.HasValue)
            {
                var poll = await _context.polls.SingleOrDefaultAsync(p => p.Id == pollId && p.IsPublished);
                polls = [poll!];
            }
            else
            {
                polls = await _context.polls
                    .Where(p => p.IsPublished && p.StartsAt == DateOnly.FromDateTime(DateTime.UtcNow))
                    .ToListAsync();
            }

            // TODO: Send Email For Members Only
            var users = await _userManager.Users.ToListAsync();

            foreach(var poll in polls)
            {
                foreach(var user in users)
                {
                    var origin = _httpContextAccessor.HttpContext?.Request.Headers.Origin;

                    var placeHolder = new Dictionary<string, string>
                    {
                            {"{{name}}",user.FirstName},
                            {"{{pollTitle}}",poll.Title},
                            {"{{endDate}}",poll.EndsAt.ToString()},
                            {"{{url}}",$"{origin}/polls/start/{poll.Id}"}
                    };

                    var emailBody = EmailBodyBuilder.GenrateEmailBody("PollNotification", placeHolder);            

                    await _emailSender.SendEmailAsync(user.Email!,$"Survey Basket: New Poll {poll.Title} Is Published !!.", emailBody);
                }
            }
        }
    }
}
