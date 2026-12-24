using System.Text.Json;
using TaskProjectTracker.Exceptions;
using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Patterns;

namespace TaskProjectTracker.Services;

/// <summary>
/// Generic JSON persistence: FileManager&lt;TaskItem&gt;, FileManager&lt;Project&gt; and FileManager&lt;User&gt;
/// all use this one class. Protects data: a missing/empty file gives an empty list, a malformed file is
/// copied to a .bak file before anything is overwritten, and saving writes a temp file first.
/// </summary>
public class FileManager<T> : IDataStore<T>
{
    private static readonly JsonSerializerOptions Options = new JsonSerializerOptions { WriteIndented = true };

    private readonly string _filePath;
    private readonly Logger _logger = Logger.GetInstance();

    public string? LastLoadWarning { get; private set; }

    public FileManager(string filePath)
    {
        _filePath = filePath;
    }

    public List<T> Load()
    {
        LastLoadWarning = null;
        string fileName = Path.GetFileName(_filePath);

        try
        {
            if (!File.Exists(_filePath))
            {
                _logger.Log($"{fileName} not found - starting with an empty list.");
                return new List<T>();
            }

            string json = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                _logger.Log($"{fileName} is empty - starting with an empty list.");
                return new List<T>();
            }

            List<T>? items = JsonSerializer.Deserialize<List<T>>(json);
            if (items == null)
            {
                _logger.Log($"{fileName} contained no records.");
                return new List<T>();
            }

            _logger.Log($"Loaded {items.Count} record(s) from {fileName}.");
            return items;
        }
        catch (Exception ex) when (ex is JsonException || ex is InvalidTaskDataException)
        {
            return HandleCorruptFile(fileName, ex.Message);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            LastLoadWarning = $"{fileName} could not be read ({ex.Message}). Starting with an empty list.";
            _logger.LogError(LastLoadWarning);
            return new List<T>();
        }
    }

    public void Save(List<T> items)
    {
        string fileName = Path.GetFileName(_filePath);
        try
        {
            string? folder = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string json = JsonSerializer.Serialize(items, Options);
            string tempPath = _filePath + ".tmp";
            File.WriteAllText(tempPath, json);

            if (File.Exists(_filePath))
            {
                File.Copy(_filePath, _filePath + ".bak", true);
            }
            File.Move(tempPath, _filePath, true);

            _logger.Log($"Saved {items.Count} record(s) to {fileName}.");
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is NotSupportedException)
        {
            _logger.LogError($"Could not save {fileName}: {ex.Message}");
            throw new DataFileException($"Could not save {fileName}: {ex.Message}", ex);
        }
    }

    // Keeps a copy of the unreadable file so no data is silently destroyed.
    private List<T> HandleCorruptFile(string fileName, string reason)
    {
        string backupPath = $"{_filePath}.corrupt-{DateTime.Now:yyyyMMdd-HHmmss}.bak";
        try
        {
            File.Copy(_filePath, backupPath, true);
            LastLoadWarning = $"{fileName} is malformed and was not loaded. A copy was kept as {Path.GetFileName(backupPath)}.";
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            LastLoadWarning = $"{fileName} is malformed and could not be backed up ({ex.Message}).";
        }

        _logger.LogError($"{LastLoadWarning} Reason: {reason}");
        return new List<T>();
    }
}
