using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Models;

namespace TaskProjectTracker.Patterns;

/// <summary>
/// OBSERVER pattern (the "subject"): TaskManager tells this publisher that something happened
/// and the publisher tells every registered observer. TaskManager does not know who is listening.
/// </summary>
public class TaskEventPublisher
{
    private readonly List<ITaskObserver> _observers = new List<ITaskObserver>();

    public int ObserverCount => _observers.Count;

    public void Register(ITaskObserver observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public void Unregister(ITaskObserver observer)
    {
        _observers.Remove(observer);
    }

    public void Notify(string eventType, TaskItem task, string details)
    {
        foreach (ITaskObserver observer in _observers)
        {
            try
            {
                observer.OnTaskEvent(eventType, task, details);
            }
            catch (Exception ex)
            {
                // One faulty observer must not stop the others or crash the program.
                Logger.GetInstance().LogError($"Observer {observer.Name} failed: {ex.Message}");
            }
        }
    }
}
