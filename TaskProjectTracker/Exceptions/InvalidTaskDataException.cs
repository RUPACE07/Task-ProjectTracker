namespace TaskProjectTracker.Exceptions;

/// <summary>Thrown when data breaks a business rule (empty title, bad ID, invalid status change...).</summary>
public class InvalidTaskDataException : Exception
{
    public InvalidTaskDataException(string message) : base(message)
    {
    }
}
