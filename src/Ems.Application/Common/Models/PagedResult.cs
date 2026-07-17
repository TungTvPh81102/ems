namespace Ems.Application.Common.Models;

/// <summary>Server-side paginated result used by DataTables endpoints.</summary>
public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();
    public int TotalCount { get; init; }
    public int FilteredCount { get; init; }
    public int Page { get; init; }
    public int PageSize { get; init; }

    public static PagedResult<T> Create(IReadOnlyList<T> items, int total, int filtered, int page, int pageSize)
        => new() { Items = items, TotalCount = total, FilteredCount = filtered, Page = page, PageSize = pageSize };
}

/// <summary>Query parameters for server-side paged/sorted/filtered lists.</summary>
public class DataQuery
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Search { get; set; }
    public string? SortBy { get; set; }
    public bool SortDescending { get; set; }
}

/// <summary>Lightweight operation result carrying success/error and an optional payload.</summary>
public class OperationResult
{
    public bool Succeeded { get; init; }
    public string? Error { get; init; }
    public long? Id { get; init; }

    public static OperationResult Ok(long? id = null) => new() { Succeeded = true, Id = id };
    public static OperationResult Fail(string error) => new() { Succeeded = false, Error = error };
}
