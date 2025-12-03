namespace SurveyBasketApi.Services.Repository
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<OneOf<T,Error>> GetAsync(int id);
        Task<OneOf<T>> AddAsync(T entity);
        Task<OneOf<bool,Error>> DeleteAsync(int id);
    }
}
