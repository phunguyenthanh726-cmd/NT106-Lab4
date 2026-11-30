namespace Bai7.Models;

public sealed class PageResult<T>
{
    public PageResult(IReadOnlyList<T> items, int page, int pageSize, int totalCount)
    {
        ArgumentNullException.ThrowIfNull(items);
        if (page < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "Trang bắt đầu từ 1.");
        }

        if (pageSize < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Kích thước trang phải lớn hơn 0.");
        }

        if (totalCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(totalCount), "Tổng số mục không được âm.");
        }

        var totalPages = Math.Max(1, (int)Math.Ceiling((double)totalCount / pageSize));
        if (page > totalPages)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "Trang vượt quá tổng số trang.");
        }

        Items = items;
        Page = page;
        PageSize = pageSize;
        TotalCount = totalCount;
        TotalPages = totalPages;
    }

    public IReadOnlyList<T> Items { get; }
    public int Page { get; }
    public int PageSize { get; }
    public int TotalCount { get; }
    public int TotalPages { get; }
}
