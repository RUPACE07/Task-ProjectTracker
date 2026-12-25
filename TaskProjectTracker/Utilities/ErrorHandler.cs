using TaskProjectTracker.Exceptions;
using TaskProjectTracker.Patterns;

namespace TaskProjectTracker.Utilities;

/// <summary>
/// One place that turns exceptions into clear messages, so ordinary bad input never crashes the program.
/// Every error is shown to the user AND written to the log. InputEndedException is not caught here
/// because it means the console was closed and the program should stop.
/// </summary>
public static class ErrorHandler
{
    public static bool Try(Action action)
    {
        try
        {
            action();
            return true;
        }
        catch (Exception ex) when (ex is DuplicateIdException
                                   || ex is EntityNotFoundException
                                   || ex is InvalidTaskDataException
                                   || ex is DataFileException
                                   || ex is ArgumentException)
        {
            ConsoleUI.Error(ex.Message);
            Logger.GetInstance().LogError($"{ex.GetType().Name}: {ex.Message}");
            return false;
        }
        catch (Exception ex) when (ex is not InputEndedException)
        {
            ConsoleUI.Error("An unexpected problem occurred: " + ex.Message);
            Logger.GetInstance().LogError($"Unexpected {ex.GetType().Name}: {ex}");
            return false;
        }
    }
}
