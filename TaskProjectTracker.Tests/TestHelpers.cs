using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Models;
using TaskProjectTracker.Patterns;

namespace TaskProjectTracker.Tests;

/// <summary>
/// A fake storage object that keeps records in memory. Because TaskManager only depends on the
/// IDataStore interface, tests can use this instead of real files (this is the benefit of loose coupling).
/// </summary>
public class InMemoryStore<T> : IDataStore<T>
{
    public List<T> Items { get; set; } = new List<T>();

    public int SaveCount { get; private set; }

    public string? LastLoadWarning => null;

    public List<T> Load()
    {
        return new List<T>(Items);
    }

    public void Save(List<T> items)
    {
        SaveCount++;
        Items = new List<T>(items);
    }
}

/// <summary>An observer that remembers the events it receives, so tests can check the Observer pattern.</summary>
public class RecordingObserver : ITaskObserver
{
    public string Name => "RecordingObserver";

    public List<string> Events { get; } = new List<string>();

    public void OnTaskEvent(string eventType, TaskItem task, string details)
    {
        Events.Add($"{eventType}:{task.Id}");
    }
}

public static class TestHelper
{
    /// <summary>Creates an empty temporary folder and points the Logger at a file inside it.</summary>
    public static string CreateTempFolder()
    {
        string folder = Path.Combine(Path.GetTempPath(), "TaskTrackerTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        Logger.GetInstance().Configure(Path.Combine(folder, "test.log"));
        return folder;
    }

    public static void DeleteFolder(string folder)
    {
        if (Directory.Exists(folder))
        {
            Directory.Delete(folder, true);
        }
    }

    public static TaskItem MakeTask(int id, string title, int daysFromToday, Priority priority = Priority.Medium,
        string assignee = "Alice", WorkStatus status = WorkStatus.ToDo)
    {
        TaskItem task = new TaskItem(id, title, "", DateTime.Today.AddDays(daysFromToday), priority, assignee);
        task.Status = status;
        return task;
    }
}
