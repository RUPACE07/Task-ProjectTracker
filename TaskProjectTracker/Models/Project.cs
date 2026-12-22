namespace TaskProjectTracker.Models;

/// <summary>A group of related tasks, e.g. "Website Redesign".</summary>
public class Project : TrackerEntity
{
    private string _description = "";
    private DateTime _deadline = DateTime.Today;

    public string Description
    {
        get => _description;
        set => _description = value?.Trim() ?? "";
    }

    public DateTime Deadline
    {
        get => _deadline;
        set => _deadline = value.Date;
    }

    public Project()
    {
    }

    public Project(int id, string name, string description, DateTime deadline) : base(id, name)
    {
        Description = description;
        Deadline = deadline;
    }

    public override string Describe()
    {
        return $"Project #{Id} {Name} | deadline {Deadline:yyyy-MM-dd} | {Description}";
    }
}
