namespace TaskProjectTracker.Interfaces;

/// <summary>
/// A generic place to load and save a list of records. Managers depend on this interface,
/// not on the file code, so the storage can be replaced (loose coupling) and tested.
/// </summary>
public interface IDataStore<T>
{
    /// <summary>Warning text from the last Load (e.g. malformed file), or null if all was fine.</summary>
    string? LastLoadWarning { get; }

    List<T> Load();

    void Save(List<T> items);
}
