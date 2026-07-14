namespace Domain.Exceptions;

/// <summary>
/// Base class for expected, domain-level exceptions. These are translated
/// into meaningful HTTP responses by the global error-handling middleware.
/// </summary>
public abstract class AppException : Exception
{
    protected AppException(string message) : base(message) { }
}
