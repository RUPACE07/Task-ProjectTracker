using TaskProjectTracker.Models;

namespace TaskProjectTracker.Services;

/// <summary>
/// Searching algorithms working on real task records.
/// LINEAR SEARCH: look at every item from the start until we find what we want. O(n). Works on any list.
/// BINARY SEARCH: repeatedly halve a list that is ALREADY SORTED by the search key. O(log n).
/// </summary>
public static class SearchService
{
    /// <summary>Linear search by ID. Returns null when not found. Time complexity O(n).</summary>
    public static TaskItem? LinearSearchById(List<TaskItem> tasks, int id)
    {
        foreach (TaskItem task in tasks)
        {
            if (task.Id == id)
            {
                return task;
            }
        }
        return null;
    }

    /// <summary>Linear search by title (partial, not case sensitive). Time complexity O(n).</summary>
    public static List<TaskItem> LinearSearchByTitle(List<TaskItem> tasks, string keyword)
    {
        List<TaskItem> matches = new List<TaskItem>();
        foreach (TaskItem task in tasks)
        {
            if (task.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            {
                matches.Add(task);
            }
        }
        return matches;
    }

    /// <summary>Linear search by assignee (partial, not case sensitive). Time complexity O(n).</summary>
    public static List<TaskItem> LinearSearchByAssignee(List<TaskItem> tasks, string name)
    {
        List<TaskItem> matches = new List<TaskItem>();
        foreach (TaskItem task in tasks)
        {
            if (task.Assignee.Contains(name, StringComparison.OrdinalIgnoreCase))
            {
                matches.Add(task);
            }
        }
        return matches;
    }

    /// <summary>
    /// Binary search by ID. The list MUST already be sorted by ID (ascending), otherwise the
    /// result is wrong. Time complexity O(log n).
    /// </summary>
    public static TaskItem? BinarySearchById(List<TaskItem> tasksSortedById, int id)
    {
        int left = 0;
        int right = tasksSortedById.Count - 1;

        while (left <= right)
        {
            int middle = left + (right - left) / 2;

            if (tasksSortedById[middle].Id == id)
            {
                return tasksSortedById[middle];
            }

            if (tasksSortedById[middle].Id < id)
            {
                left = middle + 1;   // look in the right half
            }
            else
            {
                right = middle - 1;  // look in the left half
            }
        }
        return null;
    }
}

