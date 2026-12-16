namespace Mehedi.Application.SharedKernel.Enums;

/// <summary>
/// ValidationSeverity enum to understand validation severity 
/// </summary>
public enum ValidationSeverity
{
    /// <summary>The input is invalid.</summary>
    Error = 0,
    /// <summary>The input is accepted but questionable.</summary>
    Warning = 1,
    /// <summary>Informational only.</summary>
    Info = 2
}
