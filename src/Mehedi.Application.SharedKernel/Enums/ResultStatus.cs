namespace Mehedi.Application.SharedKernel.Enums;

/// <summary>
/// ResultStatus enum, will be useful during http responses
/// </summary>
public enum ResultStatus
{
    /// <summary>The operation succeeded (HTTP 200).</summary>
    Ok,
    /// <summary>The operation failed; see <c>Errors</c>.</summary>
    Error,
    /// <summary>The caller is authenticated but not allowed (HTTP 403).</summary>
    Forbidden,
    /// <summary>The caller is not authenticated (HTTP 401).</summary>
    Unauthorized,
    /// <summary>The request failed validation (HTTP 400).</summary>
    Invalid,
    /// <summary>The requested resource was not found (HTTP 404).</summary>
    NotFound,
    /// <summary>The request conflicts with the resource's current state (HTTP 409).</summary>
    Conflict,
    /// <summary>An unexpected failure occurred (HTTP 500).</summary>
    CriticalError,
    /// <summary>A dependency is unavailable; the caller may retry (HTTP 503).</summary>
    Unavailable
}
