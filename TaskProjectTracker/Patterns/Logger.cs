using TaskProjectTracker.Utilities;

namespace TaskProjectTracker.Patterns;

/// <summary>
/// SINGLETON pattern: only one Logger exists in the whole program, so every class writes to the
/// same log file. The constructor is private; everyone calls Logger.GetInstance().
/// </summary>
public class Logger
{
    // 1. Private static instance
    private static Logger? instance;

    private string _logFilePath = AppPaths.LogFile;

    // 2. Private constructor - nobody else can create a Logger
    private Logger()
    {
    }

    // 3. Public static method to get the one instance
    public static Logger GetInstance()
    {
        if (instance == null)
        {
            instance = new Logger();
        }
        return instance;
    }

    public string LogFilePath => _logFilePath;

    /// <summary>Changes the log file (used at start-up and by unit tests).</summary>
    public void Configure(string logFilePath)
    {
        _logFilePath = logFilePath;
    }

    public void Log(string message)
    {
        Write("INFO", message);
    }

    public void LogWarning(string message)
    {
        Write("WARN", message);
    }

    public void LogError(string message)
    {
        Write("ERROR", message);
    }

    private void Write(string level, string message)
    {
        string line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
        try
        {
            string? folder = Path.GetDirectoryName(_logFilePath);
            if (!string.IsNullOrEmpty(folder))
            {
                Directory.CreateDirectory(folder);
            }
            File.AppendAllText(_logFilePath, line + Environment.NewLine);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            // The program must keep working even if logging fails, so we only warn on screen.
            Console.Error.WriteLine($"Unable to write to log file: {ex.Message}");
        }
    }

    /// <summary>Returns the last few log lines (empty list if there is no log file yet).</summary>
    public List<string> ReadLastLines(int count)
    {
        List<string> result = new List<string>();
        try
        {
            if (!File.Exists(_logFilePath))
            {
                return result;
            }
            string[] lines = File.ReadAllLines(_logFilePath);
            int start = Math.Max(0, lines.Length - count);
            for (int i = start; i < lines.Length; i++)
            {
                result.Add(lines[i]);
            }
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            result.Add("Could not read log file: " + ex.Message);
        }
        return result;
    }
}
