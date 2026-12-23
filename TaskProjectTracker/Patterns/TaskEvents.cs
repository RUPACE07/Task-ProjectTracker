namespace TaskProjectTracker.Patterns;

/// <summary>Names of the events that TaskManager publishes to its observers.</summary>
public static class TaskEvents
{
    public const string Created = "TaskCreated";
    public const string Updated = "TaskUpdated";
    public const string Deleted = "TaskDeleted";
    public const string StatusChanged = "StatusChanged";
}
