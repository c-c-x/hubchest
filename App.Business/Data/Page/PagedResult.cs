namespace App.Business.Data.Page
{
    
    public class PagedResult<T>(int totalCount, IReadOnlyList<T> items) : IPagedResult<T>
    {
        public int TotalCount { get; } = totalCount;
        public IReadOnlyList<T> Items { get; } = items;
    }

}