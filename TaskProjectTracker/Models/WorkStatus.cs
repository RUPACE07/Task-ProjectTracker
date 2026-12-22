namespace TaskProjectTracker.Models;

/// <summary>
/// Progress of a task. Named WorkStatus (not TaskStatus) to avoid a clash with
/// System.Threading.Tasks.TaskStatus, which C# imports automatically.
/// </summary>
public enum WorkStatus
{
    ToDo = 0,
    InProgress = 1,
    Done = 2
}
