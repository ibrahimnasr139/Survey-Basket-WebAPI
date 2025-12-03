namespace SurveyBasketApi.Services.ImplementRepository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext context;
        public IPollRepository _PollRepository { get; private set; }
        public IQuestionRepository _QuestionRepository { get; private set; }
        public IVoteRepository _voteRepository { get; private set; }
        public IResultRepository _resultRepository { get; private set; }

        public UnitOfWork(AppDbContext context , 
            IPollRepository pollRepository ,
            IQuestionRepository questionRepository ,
            IVoteRepository voteRepository ,
            IResultRepository resultRepository)
        {
            this.context = context;
            this._PollRepository = pollRepository;
            this._QuestionRepository = questionRepository;
            this._voteRepository = voteRepository;
            this._resultRepository = resultRepository;
        }
        public async Task<int> CompleteAsync()
        {
            return await context.SaveChangesAsync();
        }
    }
}
