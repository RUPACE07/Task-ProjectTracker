namespace TaskProjectTracker.Exceptions;

/// <summary>Thrown when the console input stream ends (e.g. Ctrl+Z), so the menu can exit cleanly.</summary>
public class InputEndedException : Exception
{
    public InputEndedException() : base("Console input ended.")
    {
    }
}
