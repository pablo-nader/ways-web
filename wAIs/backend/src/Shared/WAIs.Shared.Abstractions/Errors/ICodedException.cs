namespace WAIs.Shared.Abstractions.Errors;

/// <summary>Marker interface for module exceptions carrying a stable error code and HTTP status.</summary>
public interface ICodedError
{
    /// <summary>Stable string code identifying the error class (e.g. "auth.invalid_credentials").</summary>
    string Code { get; }

    /// <summary>HTTP status code that should be returned to the client.</summary>
    int HttpStatus { get; }
}
