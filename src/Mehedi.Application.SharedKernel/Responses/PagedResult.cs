using System.Text.Json.Serialization;

namespace Mehedi.Application.SharedKernel.Responses;

/// <summary>
/// PagedResult will be useful on http response generation
/// </summary>
/// <typeparam name="T">The type of the page of data.</typeparam>
/// <param name="pagedInfo">Paging details.</param>
/// <param name="value">The page of data.</param>
public class PagedResult<T>(PagedInfo pagedInfo, T value) : Result<T>(value)
{
    /// <summary>Paging details for <see cref="Result{T}.Value"/>.</summary>
    [JsonInclude]
    public PagedInfo PagedInfo { get; init; } = pagedInfo;
}
