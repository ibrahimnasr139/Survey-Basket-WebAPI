namespace SurveyBasketApi.Services.Repository
{
    public interface IUnitOfWork
    {
        IPollRepository _PollRepository { get; }
        IQuestionRepository _QuestionRepository { get; }
        IVoteRepository _voteRepository { get; }
        IResultRepository _resultRepository { get; }
        Task<int> CompleteAsync();
    }
}
