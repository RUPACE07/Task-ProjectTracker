namespace TaskProjectTracker.Utilities;

/// <summary>
/// Works out where the Data, Logs and Reports folders are. It walks up from the program's
/// folder until it finds the solution file, so the files are easy to find next to the .sln.
/// Set the environment variable TASKTRACKER_HOME to use a different folder (useful for testing).
/// </summary>
public static class AppPaths
{
    public static string Root { get; } = FindRoot();

    public static string DataDir => Path.Combine(Root, "Data");
    public static string LogsDir => Path.Combine(Root, "Logs");
    public static string ReportsDir => Path.Combine(Root, "Reports");

    public static string TasksFile => Path.Combine(DataDir, "tasks.json");
    public static string ProjectsFile => Path.Combine(DataDir, "projects.json");
    public static string UsersFile => Path.Combine(DataDir, "users.json");
    public static string LogFile => Path.Combine(LogsDir, "application.log");

    private static string FindRoot()
    {
        string? fromEnvironment = Environment.GetEnvironmentVariable("TASKTRACKER_HOME");
        if (!string.IsNullOrWhiteSpace(fromEnvironment))
        {
            return fromEnvironment;
        }

        DirectoryInfo? folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (folder != null)
        {
            if (folder.GetFiles("*.sln").Length > 0 || folder.GetFiles("*.slnx").Length > 0)
            {
                return folder.FullName;
            }
            folder = folder.Parent;
        }
        return AppContext.BaseDirectory;
    }
}
