namespace Domain.Exceptions;

/// <summary>
/// Thrown when authentication fails (bad credentials, invalid/expired token).
/// Maps to HTTP 401.
/// </summary>
public class UnauthorizedException : AppException
{
    public UnauthorizedException(string message) : base(message) { }
}
