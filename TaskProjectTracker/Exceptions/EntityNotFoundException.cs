namespace TaskProjectTracker.Exceptions;

/// <summary>Thrown when a task, project or user with the requested ID does not exist.</summary>
public class EntityNotFoundException : Exception
{
    public int Id { get; }

    public EntityNotFoundException(string entityType, int id)
        : base($"No {entityType} with ID {id} was found.")
    {
        Id = id;
    }
}
