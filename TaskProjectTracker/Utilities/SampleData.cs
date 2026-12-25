using TaskProjectTracker.Models;

namespace TaskProjectTracker.Utilities;

/// <summary>
/// Demo records for the screencast. Dates are relative to "today" so there is always a mix of
/// overdue and upcoming tasks. The menu only ADDS missing IDs - it never overwrites real data.
/// </summary>
public static class SampleData
{
    public static List<User> GetUsers()
    {
        return new List<User>
        {
            new User(1, "Alice", "alice@example.com"),
            new User(2, "Bob", "bob@example.com"),
            new User(3, "Carol", "carol@example.com"),
            new User(4, "Dave", "dave@example.com")
        };
    }

    public static List<Project> GetProjects(DateTime today)
    {
        return new List<Project>
        {
            new Project(1, "Website Redesign", "New company website", today.AddDays(20)),
            new Project(2, "Documentation Pack", "Manuals and API docs", today.AddDays(30)),
            new Project(3, "Sprint 12 Delivery", "Release of sprint 12", today.AddDays(10))
        };
    }

    public static List<TaskItem> GetTasks(DateTime today)
    {
        return new List<TaskItem>
        {
            Make(1, "Design login page", "Mock-ups and HTML", today.AddDays(-5), Priority.High, "Alice", WorkStatus.InProgress, 1),
            Make(2, "Set up database schema", "Tables for users and orders", today.AddDays(-2), Priority.High, "Bob", WorkStatus.ToDo, 1),
            Make(3, "Write API documentation", "Document all endpoints", today.AddDays(3), Priority.Medium, "Carol", WorkStatus.ToDo, 2),
            Make(4, "Fix payment bug", "Rounding error at checkout", today.AddDays(1), Priority.High, "Dave", WorkStatus.InProgress, 1),
            Make(5, "Create user manual", "PDF for customers", today.AddDays(10), Priority.Low, "Alice", WorkStatus.ToDo, 2),
            Make(6, "Prepare sprint demo", "Slides and live demo", today.AddDays(5), Priority.Medium, "Bob", WorkStatus.ToDo, 3),
            Make(7, "Review pull requests", "Open PRs from last week", today.AddDays(-1), Priority.Medium, "Carol", WorkStatus.InProgress, 3),
            Make(8, "Update project README", "Add setup instructions", today.AddDays(14), Priority.Low, "Dave", WorkStatus.ToDo, 2),
            Make(9, "Set up CI pipeline", "Build and test on every push", today.AddDays(-10), Priority.High, "Alice", WorkStatus.Done, 1),
            Make(10, "Install development tools", "IDE and SDK for new hires", today.AddDays(-12), Priority.Low, "Dave", WorkStatus.Done, 3),
            Make(11, "Plan release notes", "Collect changes for notes", today.AddDays(6), Priority.Medium, "Carol", WorkStatus.ToDo, 3)
        };
    }

    private static TaskItem Make(int id, string title, string description, DateTime due, Priority priority,
        string assignee, WorkStatus status, int projectId)
    {
        TaskItem task = new TaskItem(id, title, description, due, priority, assignee);
        task.Status = status;
        task.ProjectId = projectId;
        return task;
    }
}
