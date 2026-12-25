using System.Text;
using TaskProjectTracker.Exceptions;
using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Models;

namespace TaskProjectTracker.Reports;

/// <summary>Writes the report as a CSV file that opens in Excel.</summary>
public class CsvReportExporter : IReportExporter
{
    public string FormatName => "CSV";

    public string FileExtension => "csv";

    public void Export(string filePath, ReportData data)
    {
        StringBuilder text = new StringBuilder();
        text.AppendLine("Section,ID,Title,DueDate,DaysFromToday,Priority,Status,Assignee");

        foreach (TaskItem task in data.Overdue)
        {
            text.AppendLine(TaskRow("Overdue", task, data.GeneratedOn));
        }
        foreach (TaskItem task in data.Upcoming)
        {
            text.AppendLine(TaskRow("Upcoming", task, data.GeneratedOn));
        }

        text.AppendLine();
        text.AppendLine("Section,ProjectID,ProjectName,TotalTasks,DoneTasks,PercentComplete");
        foreach (ProjectSummary project in data.Projects)
        {
            text.AppendLine($"Project,{project.ProjectId},{Escape(project.ProjectName)},{project.TotalTasks},{project.DoneTasks},{project.PercentComplete}");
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

    private static string TaskRow(string section, TaskItem task, DateTime today)
    {
        return $"{section},{task.Id},{Escape(task.Title)},{task.DueDate:yyyy-MM-dd},{task.DaysUntilDue(today)},{task.Priority},{task.Status},{Escape(task.Assignee)}";
    }

    // Wraps a value in quotes when it contains a comma or a quote, so the columns stay correct.
    private static string Escape(string value)
    {
        if (value.Contains(',') || value.Contains('"'))
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
        return value;
    }
}
