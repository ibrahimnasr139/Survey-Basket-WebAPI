namespace SurveyBasketApi.Contract.Common
{
    public class RequestFilters
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public string? SearchValue { get; init; }
        public string? SortColumn { get; init; }
        public string? SortDirections { get; init; } = "ASC";
    }
}
