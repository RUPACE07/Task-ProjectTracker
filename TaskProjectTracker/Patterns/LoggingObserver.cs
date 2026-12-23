using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Models;

namespace TaskProjectTracker.Patterns;

/// <summary>OBSERVER pattern: writes every task event to the TXT log file.</summary>
public class LoggingObserver : ITaskObserver
{
    public string Name => "LoggingObserver";

    public void OnTaskEvent(string eventType, TaskItem task, string details)
    {
        Logger.GetInstance().Log($"{eventType}: task #{task.Id} \"{task.Title}\" - {details}");
    }
}
