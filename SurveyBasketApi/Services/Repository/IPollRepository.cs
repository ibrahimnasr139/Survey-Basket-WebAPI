namespace SurveyBasketApi.Services.Repository
{
    public interface IPollRepository : IRepository<Poll>
    {
        Task<OneOf<Poll,Error>> AddPollAsync(Poll newpoll);
        Task<OneOf<bool,Error>> UpdateAsync(int id, Poll poll);
        Task<OneOf<bool,Error>> TogglePublishStatusAsync(int id);
        Task<OneOf<List<PollResponce>>> AllPollPublishedAsync();
    }
}
