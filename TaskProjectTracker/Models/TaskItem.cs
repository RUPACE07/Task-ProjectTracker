using System.Text.Json.Serialization;
using TaskProjectTracker.Exceptions;

namespace TaskProjectTracker.Models;

/// <summary>A single piece of work. Its Name is the task title.</summary>
public class TaskItem : TrackerEntity
{
    private string _description = "";
    private string _assignee = "Unassigned";
    private DateTime _dueDate = DateTime.Today;
    private Priority _priority = Priority.Medium;
    private WorkStatus _status = WorkStatus.ToDo;

    /// <summary>Friendly alias for Name (the task title). Not stored separately in JSON.</summary>
    [JsonIgnore]
    public string Title
    {
        get => Name;
        set => Name = value;
    }

    public string Description
    {
        get => _description;
        set => _description = value?.Trim() ?? "";
    }

    /// <summary>Only the date part is kept, so a task due "today" is never overdue today.</summary>
    public DateTime DueDate
    {
        get => _dueDate;
        set => _dueDate = value.Date;
    }

    public Priority Priority
    {
        get => _priority;
        set
        {
            if (!Enum.IsDefined(value))
            {
                throw new InvalidTaskDataException("Priority must be Low, Medium or High.");
            }
            _priority = value;
        }
    }

    public string Assignee
    {
        get => _assignee;
        set => _assignee = string.IsNullOrWhiteSpace(value) ? "Unassigned" : value.Trim();
    }

    public WorkStatus Status
    {
        get => _status;
        set
        {
            if (!Enum.IsDefined(value))
            {
                throw new InvalidTaskDataException("Status must be ToDo, InProgress or Done.");
            }
            _status = value;
        }
    }

    /// <summary>ID of the project this task belongs to. 0 means "no project".</summary>
    public int ProjectId { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    // Used by the JSON deserialiser.
    public TaskItem()
    {
    }

    // Constructor overloading: a full constructor and a short one.
    public TaskItem(int id, string title, string description, DateTime dueDate, Priority priority, string assignee)
        : base(id, title)
    {
        Description = description;
        DueDate = dueDate;
        Priority = priority;
        Assignee = assignee;
    }

    public TaskItem(int id, string title, DateTime dueDate)
        : this(id, title, "", dueDate, Priority.Medium, "Unassigned")
    {
    }

    /// <summary>Changes the status. Setting the same status again is treated as invalid input.</summary>
    public void ChangeStatus(WorkStatus newStatus)
    {
        if (!Enum.IsDefined(newStatus))
        {
            throw new InvalidTaskDataException("Status must be ToDo, InProgress or Done.");
        }
        if (newStatus == _status)
        {
            throw new InvalidTaskDataException($"Task #{Id} already has the status {_status}.");
        }
        _status = newStatus;
    }

    /// <summary>A task is overdue when it is not Done and its due date is before today.</summary>
    public bool IsOverdue(DateTime today)
    {
        return Status != WorkStatus.Done && DueDate < today.Date;
    }

    /// <summary>A task is upcoming when it is not Done and due from today up to 'days' days ahead.</summary>
    public bool IsUpcoming(DateTime today, int days)
    {
        return Status != WorkStatus.Done && DueDate >= today.Date && DueDate <= today.Date.AddDays(days);
    }

    public int DaysUntilDue(DateTime today)
    {
        return (DueDate - today.Date).Days;
    }

    /// <summary>Checks data loaded from a file (the setters only run for values that are present).</summary>
    public void Validate()
    {
        if (Id <= 0)
        {
            throw new InvalidTaskDataException("Task has an invalid ID.");
        }
        if (string.IsNullOrWhiteSpace(Name))
        {
            throw new InvalidTaskDataException($"Task #{Id} has no title.");
        }
    }

    public override string Describe()
    {
        return $"#{Id} {Title} | due {DueDate:yyyy-MM-dd} | {Priority} | {Status} | {Assignee}";
    }
}
