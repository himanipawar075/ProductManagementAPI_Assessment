namespace Application.Common;

/// <summary>
/// Query parameters for paged collection endpoints.
/// Page numbers are 1-based. Page size is clamped to a sane maximum.
/// </summary>
public class PaginationQuery
{
    private const int MaxPageSize = 100;
    private int _pageSize = 10;
    private int _pageNumber = 1;

    public int PageNumber
    {
        get => _pageNumber;
        set => _pageNumber = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value < 1 ? 10 : (value > MaxPageSize ? MaxPageSize : value);
    }

    /// <summary>Optional free-text search term.</summary>
    public string? Search { get; set; }
}
