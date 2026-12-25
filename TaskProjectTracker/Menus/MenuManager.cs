using TaskProjectTracker.Exceptions;
using TaskProjectTracker.Models;
using TaskProjectTracker.Patterns;
using TaskProjectTracker.Reports;
using TaskProjectTracker.Services;
using TaskProjectTracker.Utilities;

namespace TaskProjectTracker.Menus;

/// <summary>Shows the main menu and sends each choice to the right screen.</summary>
public class MenuManager
{
    private readonly TaskManager _tasks;
    private readonly ProjectManager _projects;
    private readonly UserManager _users;
    private readonly ReportGenerator _reports;
    private readonly TaskMenu _taskMenu;
    private readonly ProjectMenu _projectMenu;
    private readonly TeamMenu _teamMenu;
    private readonly Logger _logger = Logger.GetInstance();

    public MenuManager(TaskManager tasks, ProjectManager projects, UserManager users, ReportGenerator reports)
    {
        _tasks = tasks;
        _projects = projects;
        _users = users;
        _reports = reports;
        _taskMenu = new TaskMenu(tasks, projects, users);
        _projectMenu = new ProjectMenu(projects, tasks);
        _teamMenu = new TeamMenu(users, tasks, projects);
    }

    public void Run()
    {
        ShowLoadWarnings();
        bool running = true;

        while (running)
        {
            ShowMainMenu();
            try
            {
                running = HandleChoice(InputValidator.ReadOptional("Choose an option: "));
            }
            catch (InputEndedException)
            {
                _logger.Log("Console input ended - leaving the menu.");
                running = false;
            }
        }
        SaveAll(false);
        Console.WriteLine("Goodbye!");
    }

    private void ShowLoadWarnings()
    {
        foreach (string? warning in new[] { _tasks.LoadWarning, _projects.LoadWarning, _users.LoadWarning })
        {
            if (warning != null)
            {
                ConsoleUI.Warning(warning);
            }
        }
    }

    private static void ShowMainMenu()
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("       TASK & PROJECT TRACKER");
        Console.WriteLine("========================================");
        Console.WriteLine(" 1. Create New Task");
        Console.WriteLine(" 2. View All Tasks");
        Console.WriteLine(" 3. Search Tasks");
        Console.WriteLine(" 4. Update Task");
        Console.WriteLine(" 5. Delete Task");
        Console.WriteLine(" 6. Change Task Status");
        Console.WriteLine(" 7. Sort Tasks");
        Console.WriteLine(" 8. Filter Tasks");
        Console.WriteLine(" 9. Manage Projects");
        Console.WriteLine("10. Manage Team Members");
        Console.WriteLine("11. View Overdue Tasks");
        Console.WriteLine("12. View Upcoming Tasks");
        Console.WriteLine("13. View Dashboard");
        Console.WriteLine("14. Generate Reports");
        Console.WriteLine("15. Save Data");
        Console.WriteLine("16. Load Sample Data (adds missing records only)");
        Console.WriteLine(" 0. Exit");
        Console.WriteLine("========================================");
    }

    // Returns false when the user chose Exit.
    private bool HandleChoice(string choice)
    {
        switch (choice)
        {
            case "1": ErrorHandler.Try(_taskMenu.CreateTask); break;
            case "2": ErrorHandler.Try(_taskMenu.ViewAll); break;
            case "3": _taskMenu.SearchMenu(); break;
            case "4": _taskMenu.UpdateMenu(); break;
            case "5": ErrorHandler.Try(_taskMenu.DeleteTask); break;
            case "6": ErrorHandler.Try(_taskMenu.ChangeStatus); break;
            case "7": _taskMenu.SortMenu(); break;
            case "8": _taskMenu.FilterMenu(); break;
            case "9": _projectMenu.Run(); break;
            case "10": _teamMenu.Run(); break;
            case "11": ErrorHandler.Try(_taskMenu.ShowOverdue); break;
            case "12": ErrorHandler.Try(_taskMenu.ShowUpcoming); break;
            case "13": ErrorHandler.Try(ShowDashboard); break;
            case "14": ReportsMenu(); break;
            case "15": ErrorHandler.Try(() => SaveAll(true)); break;
            case "16": ErrorHandler.Try(LoadSampleData); break;
            case "0": return false;
            default:
                ConsoleUI.Error("Invalid choice. Please enter a number from 0 to 16.");
                _logger.LogWarning($"Invalid main menu choice: \"{choice}\".");
                break;
        }
        return true;
    }

    // ---------- save / sample data ----------

    private void SaveAll(bool showMessage)
    {
        ErrorHandler.Try(() =>
        {
            _tasks.Save();
            _projects.Save();
            _users.Save();
            if (showMessage)
            {
                ConsoleUI.Success("All data was saved to the Data folder.");
            }
        });
    }

    // Adds sample records whose IDs are not in use yet. Existing records are never changed.
    private void LoadSampleData()
    {
        ConsoleUI.Header("LOAD SAMPLE DATA");
        Console.WriteLine("This ADDS demo tasks, projects and team members. Existing records are not changed or removed.");
        if (!InputValidator.ReadConfirmation("Add the sample data?"))
        {
            ConsoleUI.Info("Cancelled.");
            return;
        }

        _tasks.AutoSave = false;
        _projects.AutoSave = false;
        _users.AutoSave = false;
        int added = 0;
        int skipped = 0;
        try
        {
            DateTime today = DateTime.Today;
            foreach (User user in SampleData.GetUsers())
            {
                Count(ErrorHandler.Try(() => _users.AddUser(user)), ref added, ref skipped);
            }
            foreach (Project project in SampleData.GetProjects(today))
            {
                Count(ErrorHandler.Try(() => _projects.AddProject(project)), ref added, ref skipped);
            }
            foreach (TaskItem task in SampleData.GetTasks(today))
            {
                Count(ErrorHandler.Try(() => _tasks.AddTask(task)), ref added, ref skipped);
            }
        }
        finally
        {
            _tasks.AutoSave = true;
            _projects.AutoSave = true;
            _users.AutoSave = true;
        }

        SaveAll(false);
        _logger.Log($"Sample data loaded: {added} added, {skipped} skipped.");
        ConsoleUI.Success($"Sample data: {added} record(s) added, {skipped} skipped because the ID already existed.");
    }

    private static void Count(bool success, ref int added, ref int skipped)
    {
        if (success)
        {
            added++;
        }
        else
        {
            skipped++;
        }
    }

    // ---------- dashboard ----------

    private void ShowDashboard()
    {
        ConsoleUI.Header("DASHBOARD");
        DateTime now = DateTime.Now;
        Dictionary<WorkStatus, int> statusCounts = _tasks.GetStatusCounts();
        Dictionary<Priority, int> priorityCounts = _tasks.GetPriorityCounts();

        Console.WriteLine($"Total tasks: {_tasks.Count}");
        Console.WriteLine($"  To Do: {statusCounts[WorkStatus.ToDo]} | In Progress: {statusCounts[WorkStatus.InProgress]} | Done: {statusCounts[WorkStatus.Done]}");
        Console.WriteLine($"Priority: High {priorityCounts[Priority.High]} | Medium {priorityCounts[Priority.Medium]} | Low {priorityCounts[Priority.Low]}");
        Console.WriteLine($"Overdue: {_tasks.GetOverdue(now).Count} | Due in the next 7 days: {_tasks.GetUpcoming(now, 7).Count}");

        double percentDone = _tasks.Count == 0 ? 0 : Math.Round(100.0 * statusCounts[WorkStatus.Done] / _tasks.Count, 1);
        Console.WriteLine($"Overall completion: {percentDone}%");

        Console.WriteLine("\nOpen tasks per person:");
        Dictionary<string, int> workload = _tasks.GetOpenWorkloadByAssignee();
        if (workload.Count == 0)
        {
            Console.WriteLine("  (no open tasks)");
        }
        foreach (KeyValuePair<string, int> entry in workload)
        {
            Console.WriteLine($"  {entry.Key}: {entry.Value}");
        }

        Console.WriteLine("\nProject progress:");
        List<ProjectSummary> summaries = _projects.GetAllProgress(_tasks);
        if (summaries.Count == 0)
        {
            Console.WriteLine("  (no projects)");
        }
        foreach (ProjectSummary summary in summaries)
        {
            Console.WriteLine($"  {summary.ProjectName}: {summary.DoneTasks}/{summary.TotalTasks} done ({summary.PercentComplete}%)");
        }
    }

    // ---------- reports ----------

    private void ReportsMenu()
    {
        bool back = false;
        while (!back)
        {
            ConsoleUI.Header("GENERATE REPORTS");
            Console.WriteLine("1. Export overdue/upcoming report (TXT)");
            Console.WriteLine("2. Export overdue/upcoming report (CSV)");
            Console.WriteLine("3. Show project progress report");
            Console.WriteLine("4. Show recent log entries");
            Console.WriteLine("0. Back");

            switch (InputValidator.ReadOptional("Choose an option: "))
            {
                case "1": ErrorHandler.Try(() => ExportReport("txt")); break;
                case "2": ErrorHandler.Try(() => ExportReport("csv")); break;
                case "3": ErrorHandler.Try(ShowProjectProgress); break;
                case "4": ErrorHandler.Try(ShowRecentLog); break;
                case "0": back = true; break;
                default: ConsoleUI.Error("Invalid choice. Please enter a number from 0 to 4."); break;
            }
        }
    }

    private void ExportReport(string format)
    {
        int days = InputValidator.ReadOptionalInt("Include tasks due in the next how many days? (Enter for 7): ") ?? 7;
        string path = _reports.Generate(format, days, AppPaths.ReportsDir);
        ConsoleUI.Success($"Report saved to: {path}");
    }

    private void ShowProjectProgress()
    {
        List<ProjectSummary> summaries = _projects.GetAllProgress(_tasks);
        if (summaries.Count == 0)
        {
            ConsoleUI.Info("There are no projects yet.");
            return;
        }
        Console.WriteLine($"{"Project",-24} {"Done",-6} {"Total",-6} Progress");
        foreach (ProjectSummary summary in summaries)
        {
            int filled = (int)Math.Round(summary.PercentComplete / 10);
            string bar = new string('#', filled) + new string('.', 10 - filled);
            Console.WriteLine($"{ConsoleUI.Shorten(summary.ProjectName, 24),-24} {summary.DoneTasks,-6} {summary.TotalTasks,-6} [{bar}] {summary.PercentComplete}%");
        }
        _logger.Log("Project progress report viewed.");
    }

    private void ShowRecentLog()
    {
        Console.WriteLine($"Log file: {_logger.LogFilePath}");
        List<string> lines = _logger.ReadLastLines(15);
        if (lines.Count == 0)
        {
            ConsoleUI.Info("The log file is empty.");
        }
        foreach (string line in lines)
        {
            Console.WriteLine(line);
        }
    }
}
