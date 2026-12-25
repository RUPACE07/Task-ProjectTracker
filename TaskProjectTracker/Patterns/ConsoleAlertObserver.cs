using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Models;
using TaskProjectTracker.Utilities;

namespace TaskProjectTracker.Patterns;

/// <summary>OBSERVER pattern: shows a short alert on screen for important events.</summary>
public class ConsoleAlertObserver : ITaskObserver
{
    public string Name => "ConsoleAlertObserver";

    public void OnTaskEvent(string eventType, TaskItem task, string details)
    {
        if (eventType == TaskEvents.Created && task.Priority == Priority.High)
        {
            ConsoleUI.Warning($"High-priority task created: #{task.Id} {task.Title}");
        }
        else if (eventType == TaskEvents.StatusChanged && task.Status == WorkStatus.Done)
        {
            ConsoleUI.Info($"Well done! Task #{task.Id} is now complete.");
        }
    }
}
