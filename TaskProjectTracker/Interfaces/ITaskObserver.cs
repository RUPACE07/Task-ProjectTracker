using TaskProjectTracker.Models;

namespace TaskProjectTracker.Interfaces;

/// <summary>Observer pattern: anything that wants to be told when a task changes implements this.</summary>
public interface ITaskObserver
{
    string Name { get; }

    void OnTaskEvent(string eventType, TaskItem task, string details);
}
