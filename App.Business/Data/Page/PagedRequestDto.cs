namespace App.Business.Data;

public class PagedRequestDto
{
    private int _pageIndex = 1;
    private int _pageSize = 10;
    private const int MaxPageSize = 100;

    public int PageIndex
    {
        get => _pageIndex;
        set => _pageIndex = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MaxPageSize ? MaxPageSize : (value < 1 ? 1 : value);
    }

    public int StartRowIndex => (PageIndex - 1) * PageSize;
}