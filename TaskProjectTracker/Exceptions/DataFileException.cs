namespace TaskProjectTracker.Exceptions;

/// <summary>Thrown when a data file or report file cannot be written or accessed.</summary>
public class DataFileException : Exception
{
    public DataFileException(string message, Exception? inner = null) : base(message, inner)
    {
    }
}
