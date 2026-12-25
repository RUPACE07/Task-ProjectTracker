using TaskProjectTracker.Models;
using TaskProjectTracker.Services;

namespace TaskProjectTracker.Utilities;

/// <summary>Small helpers for printing headings, messages and task tables.</summary>
public static class ConsoleUI
{
    public static void Header(string title)
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("  " + title);
        Console.WriteLine("========================================");
    }

    public static void Success(string message)
    {
        Print("[OK] " + message, ConsoleColor.Green);
    }

    public static void Error(string message)
    {
        Print("[ERROR] " + message, ConsoleColor.Red);
    }

    public static void Warning(string message)
    {
        Print("[WARNING] " + message, ConsoleColor.Yellow);
    }

    public static void Info(string message)
    {
        Print(message, ConsoleColor.Cyan);
    }

    private static void Print(string message, ConsoleColor colour)
    {
        ConsoleColor original = Console.ForegroundColor;
        Console.ForegroundColor = colour;
        Console.WriteLine(message);
        Console.ForegroundColor = original;
    }

    public static string StatusText(WorkStatus status)
    {
        switch (status)
        {
            case WorkStatus.ToDo:
                return "To Do";
            case WorkStatus.InProgress:
                return "In Progress";
            default:
                return "Done";
        }
    }

    public static void PrintTasks(List<TaskItem> tasks, ProjectManager projects)
    {
        if (tasks.Count == 0)
        {
            Info("No tasks to show.");
            return;
        }

        Console.WriteLine($"{"ID",-4} {"Title",-28} {"Due",-10} {"Priority",-8} {"Status",-11} {"Assignee",-10} {"Project",-18}");
        Console.WriteLine(new string('-', 96));
        foreach (TaskItem task in tasks)
        {
            Console.WriteLine($"{task.Id,-4} {Shorten(task.Title, 28),-28} {task.DueDate:yyyy-MM-dd} {task.Priority,-8} {StatusText(task.Status),-11} {Shorten(task.Assignee, 10),-10} {Shorten(projects.GetNameOrDash(task.ProjectId), 18),-18}");
        }
        Console.WriteLine($"({tasks.Count} task(s))");
    }

    public static void PrintTaskDetails(TaskItem task, ProjectManager projects)
    {
        Console.WriteLine($"ID:          {task.Id}");
        Console.WriteLine($"Title:       {task.Title}");
        Console.WriteLine($"Description: {(task.Description.Length > 0 ? task.Description : "-")}");
        Console.WriteLine($"Due date:    {task.DueDate:yyyy-MM-dd}");
        Console.WriteLine($"Priority:    {task.Priority}");
        Console.WriteLine($"Status:      {StatusText(task.Status)}");
        Console.WriteLine($"Assignee:    {task.Assignee}");
        Console.WriteLine($"Project:     {projects.GetNameOrDash(task.ProjectId)}");
        Console.WriteLine($"Created:     {task.CreatedDate:yyyy-MM-dd HH:mm}");
    }

    public static string Shorten(string text, int maxLength)
    {
        if (text.Length <= maxLength)
        {
            return text;
        }
        return text.Substring(0, maxLength - 3) + "...";
    }

    public static void Pause()
    {
        Console.Write("\nPress Enter to continue...");
        InputValidator.ReadLine();
    }
}
