using TaskProjectTracker.Exceptions;

namespace TaskProjectTracker.Models;

/// <summary>
/// Abstract base class for everything the tracker stores (tasks, projects, users).
/// Every entity has an ID and a name, and every entity must describe itself.
/// Validation lives here so all derived classes are protected the same way (encapsulation).
/// </summary>
public abstract class TrackerEntity
{
    private int _id;
    private string _name = "";

    public int Id
    {
        get => _id;
        set
        {
            if (value <= 0)
            {
                throw new InvalidTaskDataException("ID must be a positive whole number.");
            }
            _id = value;
        }
    }

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidTaskDataException("Name/title cannot be empty.");
            }
            _name = value.Trim();
        }
    }

    // Needed so System.Text.Json can create the object before filling in its properties.
    protected TrackerEntity()
    {
    }

    protected TrackerEntity(int id, string name)
    {
        Id = id;
        Name = name;
    }

    /// <summary>One-line text description. Each subclass overrides this (polymorphism).</summary>
    public abstract string Describe();

    public override string ToString()
    {
        return Describe();
    }
}
