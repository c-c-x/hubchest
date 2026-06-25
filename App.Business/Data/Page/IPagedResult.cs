namespace App.Business.Data.Page
{
    public interface IPagedResult<T>
    {
        int TotalCount { get; }
        IReadOnlyList<T> Items { get; }   
    }
}