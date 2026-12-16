using Mehedi.Application.SharedKernel.Enums;

namespace Mehedi.Application.SharedKernel.Exceptions;

/// <summary>
/// ValidationException will be used on validation related exception
/// </summary>
public class ValidationException
{
    /// <summary>Creates an empty validation error.</summary>
    public ValidationException()
    {
    }

    /// <summary>Creates a validation error with a message.</summary>
    /// <param name="errorMessage">The error message.</param>
    public ValidationException(string errorMessage) => ErrorMessage = errorMessage;

    /// <summary>Creates a fully described validation error.</summary>
    /// <param name="identifier">The field or property the error refers to.</param>
    /// <param name="errorMessage">The error message.</param>
    /// <param name="errorCode">A machine-readable error code.</param>
    /// <param name="severity">How severe the error is.</param>
    public ValidationException(string identifier, string errorMessage, string errorCode, ValidationSeverity severity)
    {
        Identifier = identifier;
        ErrorMessage = errorMessage;
        ErrorCode = errorCode;
        Severity = severity;
    }

    /// <summary>The field or property the error refers to.</summary>
    public string Identifier { get; set; } = string.Empty;
    /// <summary>The error message.</summary>
    public string ErrorMessage { get; set; } = string.Empty;
    /// <summary>A machine-readable error code.</summary>
    public string ErrorCode { get; set; } = string.Empty;
    /// <summary>How severe the error is.</summary>
    public ValidationSeverity Severity { get; set; } = ValidationSeverity.Error;
}
