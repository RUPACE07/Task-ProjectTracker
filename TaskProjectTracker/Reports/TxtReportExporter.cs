using System.Text;
using TaskProjectTracker.Exceptions;
using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Models;

namespace TaskProjectTracker.Reports;

/// <summary>Writes the report as a readable text file.</summary>
public class TxtReportExporter : IReportExporter
{
    public string FormatName => "TXT";

    public string FileExtension => "txt";

    public void Export(string filePath, ReportData data)
    {
        StringBuilder text = new StringBuilder();
        text.AppendLine("TASK & PROJECT TRACKER - OVERDUE AND UPCOMING REPORT");
        text.AppendLine($"Generated: {data.GeneratedOn:yyyy-MM-dd HH:mm}");
        text.AppendLine($"Total tasks: {data.TotalTasks} | Done: {data.DoneTasks} | Overdue: {data.Overdue.Count} | Due in next {data.UpcomingDays} day(s): {data.Upcoming.Count}");
        text.AppendLine();

        text.AppendLine("OVERDUE TASKS");
        AppendTasks(text, data.Overdue, data.GeneratedOn, true);

        text.AppendLine();
        text.AppendLine($"UPCOMING TASKS (next {data.UpcomingDays} days)");
        AppendTasks(text, data.Upcoming, data.GeneratedOn, false);

        text.AppendLine();
        text.AppendLine("PROJECT PROGRESS");
        if (data.Projects.Count == 0)
        {
            text.AppendLine("  (no projects)");
        }
        foreach (ProjectSummary project in data.Projects)
        {
            text.AppendLine($"  #{project.ProjectId} {project.ProjectName}: {project.DoneTasks}/{project.TotalTasks} done ({project.PercentComplete}%)");
        }

        try
        {
            File.WriteAllText(filePath, text.ToString());
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            throw new DataFileException($"Could not write report file: {ex.Message}", ex);
        }
    }

    private static void AppendTasks(StringBuilder text, List<TaskItem> tasks, DateTime today, bool overdue)
    {
        if (tasks.Count == 0)
        {
            text.AppendLine("  (none)");
            return;
        }
        foreach (TaskItem task in tasks)
        {
            int days = task.DaysUntilDue(today);
            string when = overdue ? $"{-days} day(s) overdue" : (days == 0 ? "due today" : $"due in {days} day(s)");
            text.AppendLine($"  #{task.Id} {task.Title} | {task.DueDate:yyyy-MM-dd} ({when}) | {task.Priority} | {task.Status} | {task.Assignee}");
        }
    }
}
