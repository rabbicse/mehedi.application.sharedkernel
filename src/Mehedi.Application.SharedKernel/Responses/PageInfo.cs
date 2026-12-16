using System.Text.Json.Serialization;

namespace Mehedi.Application.SharedKernel.Responses;

/// <summary>
/// Paging details for a paged response.
/// </summary>
/// <param name="pageNumber">The current page number.</param>
/// <param name="pageSize">The number of records per page.</param>
/// <param name="totalPages">The total number of pages.</param>
/// <param name="totalRecords">The total number of records.</param>
public class PagedInfo(long pageNumber, long pageSize, long totalPages, long totalRecords)
{
    /// <summary>The current page number.</summary>
    [JsonInclude]
    public long PageNumber { get; private set; } = pageNumber;
    /// <summary>The number of records per page.</summary>
    [JsonInclude]
    public long PageSize { get; private set; } = pageSize;
    /// <summary>The total number of pages.</summary>
    [JsonInclude]
    public long TotalPages { get; private set; } = totalPages;
    /// <summary>The total number of records.</summary>
    [JsonInclude]
    public long TotalRecords { get; private set; } = totalRecords;

    /// <summary>Sets <see cref="PageNumber"/>.</summary>
    /// <param name="pageNumber">The new page number.</param>
    /// <returns>This instance, for chaining.</returns>
    public PagedInfo SetPageNumber(long pageNumber)
    {
        PageNumber = pageNumber;

        return this;
    }

    /// <summary>Sets <see cref="PageSize"/>.</summary>
    /// <param name="pageSize">The new page size.</param>
    /// <returns>This instance, for chaining.</returns>
    public PagedInfo SetPageSize(long pageSize)
    {
        PageSize = pageSize;

        return this;
    }

    /// <summary>Sets <see cref="TotalPages"/>.</summary>
    /// <param name="totalPages">The new total page count.</param>
    /// <returns>This instance, for chaining.</returns>
    public PagedInfo SetTotalPages(long totalPages)
    {
        TotalPages = totalPages;

        return this;
    }

    /// <summary>Sets <see cref="TotalRecords"/>.</summary>
    /// <param name="totalRecords">The new total record count.</param>
    /// <returns>This instance, for chaining.</returns>
    public PagedInfo SetTotalRecords(long totalRecords)
    {
        TotalRecords = totalRecords;

        return this;
    }
}

