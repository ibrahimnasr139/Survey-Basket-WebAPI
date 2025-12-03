namespace SurveyBasketApi.Services.ImplementRepository
{
    public class Repostiory<T> : IRepository<T> where T : class
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;
        public Repostiory(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();

        }
        public async Task<IEnumerable<T>> GetAllAsync()
        {
             return await _dbSet.ToListAsync();
        }

        public async Task<OneOf<T,Error>> GetAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);
            return entity is not null? entity : GenericErrors.ItemNotFound;
        }

        public async Task<OneOf<T>> AddAsync(T entity) 
        {
            var entry = await _dbSet.AddAsync(entity);
            return entry.Entity;
        }

        public async Task<OneOf<bool,Error>> DeleteAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);

            if (entity is null)
                return GenericErrors.ItemNotFound;

            _dbSet.Remove(entity);
            return true;
        }
    }
}
