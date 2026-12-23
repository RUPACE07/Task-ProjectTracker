namespace TaskProjectTracker.Exceptions;

/// <summary>Thrown when a record with the same ID already exists (e.g. two tasks with ID 5).</summary>
public class DuplicateIdException : Exception
{
    public int Id { get; }

    public DuplicateIdException(string entityType, int id)
        : base($"A {entityType} with ID {id} already exists.")
    {
        Id = id;
    }
}
