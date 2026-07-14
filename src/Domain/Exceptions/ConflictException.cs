namespace Domain.Exceptions;

/// <summary>
/// Thrown when an operation conflicts with the current state of a resource,
/// e.g. creating a duplicate. Maps to HTTP 409.
/// </summary>
public class ConflictException : AppException
{
    public ConflictException(string message) : base(message) { }
}
