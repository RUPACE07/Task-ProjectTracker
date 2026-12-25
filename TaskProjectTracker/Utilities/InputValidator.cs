using System.Globalization;
using TaskProjectTracker.Exceptions;
using TaskProjectTracker.Models;

namespace TaskProjectTracker.Utilities;

/// <summary>
/// Reads and validates console input. The TryParse methods are pure (no console) so they can be
/// unit tested; the Read methods keep asking until the user gives valid input.
/// </summary>
public static class InputValidator
{
    public const string DateFormat = "yyyy-MM-dd";

    // ---------- pure validation methods (unit tested) ----------

    public static bool TryParseDate(string? text, out DateTime date)
    {
        return DateTime.TryParseExact(text?.Trim(), DateFormat, CultureInfo.InvariantCulture,
            DateTimeStyles.None, out date);
    }

    public static bool TryParsePriority(string? text, out Priority priority)
    {
        priority = Priority.Medium;
        switch (Normalise(text))
        {
            case "1":
            case "low":
                priority = Priority.Low;
                return true;
            case "2":
            case "medium":
                priority = Priority.Medium;
                return true;
            case "3":
            case "high":
                priority = Priority.High;
                return true;
            default:
                return false;
        }
    }

    public static bool TryParseStatus(string? text, out WorkStatus status)
    {
        status = WorkStatus.ToDo;
        switch (Normalise(text))
        {
            case "1":
            case "todo":
                status = WorkStatus.ToDo;
                return true;
            case "2":
            case "inprogress":
                status = WorkStatus.InProgress;
                return true;
            case "3":
            case "done":
                status = WorkStatus.Done;
                return true;
            default:
                return false;
        }
    }

    private static string Normalise(string? text)
    {
        return (text ?? "").Trim().ToLower().Replace(" ", "").Replace("-", "").Replace("_", "");
    }

    // ---------- console reading methods ----------

    /// <summary>Reads one line. If the input stream has ended, throws InputEndedException.</summary>
    public static string ReadLine()
    {
        string? line = Console.ReadLine();
        if (line == null)
        {
            throw new InputEndedException();
        }
        return line.Trim();
    }

    public static string ReadOptional(string prompt)
    {
        Console.Write(prompt);
        return ReadLine();
    }

    public static string ReadRequired(string prompt)
    {
        while (true)
        {
            string text = ReadOptional(prompt);
            if (text.Length > 0)
            {
                return text;
            }
            ConsoleUI.Error("This field cannot be empty. Please try again.");
        }
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            string text = ReadOptional(prompt);
            if (int.TryParse(text, out int number) && number > 0)
            {
                return number;
            }
            ConsoleUI.Error("Please enter a positive whole number.");
        }
    }

    /// <summary>Returns null when the user just presses Enter.</summary>
    public static int? ReadOptionalInt(string prompt)
    {
        while (true)
        {
            string text = ReadOptional(prompt);
            if (text.Length == 0)
            {
                return null;
            }
            if (int.TryParse(text, out int number) && number > 0)
            {
                return number;
            }
            ConsoleUI.Error("Please enter a positive whole number, or press Enter to skip.");
        }
    }

    public static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            if (TryParseDate(ReadOptional(prompt), out DateTime date))
            {
                return date;
            }
            ConsoleUI.Error($"Invalid date. Use the format {DateFormat} (for example 2026-12-31).");
        }
    }

    public static DateTime? ReadOptionalDate(string prompt)
    {
        while (true)
        {
            string text = ReadOptional(prompt);
            if (text.Length == 0)
            {
                return null;
            }
            if (TryParseDate(text, out DateTime date))
            {
                return date;
            }
            ConsoleUI.Error($"Invalid date. Use the format {DateFormat}, or press Enter to keep the current value.");
        }
    }

    public static Priority ReadPriority(string prompt)
    {
        while (true)
        {
            if (TryParsePriority(ReadOptional(prompt), out Priority priority))
            {
                return priority;
            }
            ConsoleUI.Error("Invalid priority. Enter 1 (Low), 2 (Medium) or 3 (High).");
        }
    }

    public static Priority? ReadOptionalPriority(string prompt)
    {
        while (true)
        {
            string text = ReadOptional(prompt);
            if (text.Length == 0)
            {
                return null;
            }
            if (TryParsePriority(text, out Priority priority))
            {
                return priority;
            }
            ConsoleUI.Error("Invalid priority. Enter 1 (Low), 2 (Medium) or 3 (High), or press Enter to skip.");
        }
    }

    public static WorkStatus ReadStatus(string prompt)
    {
        while (true)
        {
            if (TryParseStatus(ReadOptional(prompt), out WorkStatus status))
            {
                return status;
            }
            ConsoleUI.Error("Invalid status. Enter 1 (To Do), 2 (In Progress) or 3 (Done).");
        }
    }

    public static bool ReadConfirmation(string prompt)
    {
        while (true)
        {
            string answer = ReadOptional(prompt + " (y/n): ").ToLower();
            if (answer == "y" || answer == "yes")
            {
                return true;
            }
            if (answer == "n" || answer == "no")
            {
                return false;
            }
            ConsoleUI.Error("Please answer y or n.");
        }
    }
}
