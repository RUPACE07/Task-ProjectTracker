using TaskProjectTracker.Models;

namespace TaskProjectTracker.Reports;

/// <summary>Everything a report needs. The exporters only format this data; they do not calculate it.</summary>
public class ReportData
{
    public DateTime GeneratedOn { get; set; }
    public int UpcomingDays { get; set; }
    public int TotalTasks { get; set; }
    public int DoneTasks { get; set; }
    public List<TaskItem> Overdue { get; set; } = new List<TaskItem>();
    public List<TaskItem> Upcoming { get; set; } = new List<TaskItem>();
    public List<ProjectSummary> Projects { get; set; } = new List<ProjectSummary>();
}
