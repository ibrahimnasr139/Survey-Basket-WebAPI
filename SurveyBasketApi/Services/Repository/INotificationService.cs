namespace SurveyBasketApi.Services.Repository
{
    public interface INotificationService
    {
        Task SendNewPollsNotification(int? pollId);
    }
}
