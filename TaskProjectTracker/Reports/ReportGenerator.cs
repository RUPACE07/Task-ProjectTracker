using TaskProjectTracker.Exceptions;
using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Models;
using TaskProjectTracker.Patterns;
using TaskProjectTracker.Services;
using TaskProjectTracker.Utilities;

namespace TaskProjectTracker.Reports;

/// <summary>Collects the report data and asks the factory for the right exporter (TXT or CSV).</summary>
public class ReportGenerator
{
    private readonly TaskManager _tasks;
    private readonly ProjectManager _projects;
    private readonly Logger _logger = Logger.GetInstance();

    public ReportGenerator(TaskManager tasks, ProjectManager projects)
    {
        _tasks = tasks;
        _projects = projects;
    }

    public ReportData BuildReportData(DateTime now, int upcomingDays)
    {
        ReportData data = new ReportData();
        data.GeneratedOn = now;
        data.UpcomingDays = upcomingDays;
        data.TotalTasks = _tasks.Count;
        data.DoneTasks = _tasks.FilterByStatus(WorkStatus.Done).Count;
        data.Overdue = _tasks.GetOverdue(now);
        data.Upcoming = _tasks.GetUpcoming(now, upcomingDays);
        data.Projects = _projects.GetAllProgress(_tasks);
        return data;
    }

    /// <summary>Creates the report file in the given folder and returns its full path.</summary>
    public string Generate(string format, int upcomingDays, string folder)
    {
        if (upcomingDays < 0)
        {
            throw new InvalidTaskDataException("The number of upcoming days cannot be negative.");
        }

        IReportExporter exporter = ReportExporterFactory.Create(format);
        ReportData data = BuildReportData(DateTime.Now, upcomingDays);

        try
        {
            Directory.CreateDirectory(folder);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            _logger.LogError($"Could not create report folder: {ex.Message}");
            throw new DataFileException($"Could not create report folder: {ex.Message}", ex);
        }

        string path = Path.Combine(folder, $"TaskReport_{DateTime.Now:yyyyMMdd_HHmmss}.{exporter.FileExtension}");

        try
        {
            exporter.Export(path, data);
        }
        catch (DataFileException ex)
        {
            _logger.LogError(ex.Message);
            throw;
        }

        _logger.Log($"Report generated ({exporter.FormatName}): {path}");
        return path;
    }

    /// <summary>Method overloading: default is a 7-day look-ahead saved in the Reports folder.</summary>
    public string Generate(string format)
    {
        return Generate(format, 7, AppPaths.ReportsDir);
    }
}
