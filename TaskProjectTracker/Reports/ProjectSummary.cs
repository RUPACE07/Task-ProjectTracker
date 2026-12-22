namespace TaskProjectTracker.Reports;

/// <summary>Progress of one project: how many of its tasks are Done.</summary>
public class ProjectSummary
{
    public int ProjectId { get; }
    public string ProjectName { get; }
    public int TotalTasks { get; }
    public int DoneTasks { get; }

    public double PercentComplete => TotalTasks == 0 ? 0 : Math.Round(100.0 * DoneTasks / TotalTasks, 1);

    public ProjectSummary(int projectId, string projectName, int totalTasks, int doneTasks)
    {
        ProjectId = projectId;
        ProjectName = projectName;
        TotalTasks = totalTasks;
        DoneTasks = doneTasks;
    }
}
