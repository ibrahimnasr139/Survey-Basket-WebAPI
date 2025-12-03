namespace SurveyBasketApi.Abstractions
{
    public class PaginatedList<T>
    {
        public List<T> Items {  get; set; }
        public int PageNumber { get; set; }
        public int TotalPages { get; set; }
        public bool HasPervious => PageNumber > 1;
        public bool HasNext => PageNumber < TotalPages;

        public PaginatedList(List<T> items, int pagenumber, int count, int pagesize)
        {
            Items = items;
            PageNumber = pagenumber;
            TotalPages = (int)Math.Ceiling(count / (double)pagesize);
        }

        public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> query, int pageNumber, int pageSize)
        {
            var count = await query.CountAsync();
            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return new PaginatedList<T>(items, pageNumber, count, pageSize);
        }
    }
}
