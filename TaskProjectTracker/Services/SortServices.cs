using TaskProjectTracker.Models;

namespace TaskProjectTracker.Services;

/// <summary>
/// Sorting algorithms working on real task records. Manual versions (Bubble and Insertion sort) are
/// written out step by step; built-in versions use List.Sort for comparison. All methods sort the
/// list they are given, so callers pass in a copy when they want to keep the original order.
/// </summary>
public static class SortService
{
    /// <summary>
    /// Bubble sort by priority, High first. Equal priorities are ordered by earlier due date, then by ID.
    /// Compares neighbours and swaps them when they are in the wrong order. O(n^2).
    /// </summary>
    public static void BubbleSortByPriority(List<TaskItem> tasks)
    {
        int n = tasks.Count;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (ShouldComePriorityAfter(tasks[j], tasks[j + 1]))
                {
                    TaskItem temp = tasks[j];
                    tasks[j] = tasks[j + 1];
                    tasks[j + 1] = temp;
                }
            }
        }
    }

    /// <summary>
    /// Insertion sort by due date, earliest first. Equal dates are ordered High priority first, then by ID.
    /// Takes each task and slides it left into the already sorted part. O(n^2) worst case, O(n) if nearly sorted.
    /// </summary>
    public static void InsertionSortByDueDate(List<TaskItem> tasks)
    {
        for (int i = 1; i < tasks.Count; i++)
        {
            TaskItem current = tasks[i];
            int j = i - 1;

            while (j >= 0 && ShouldComeDateAfter(tasks[j], current))
            {
                tasks[j + 1] = tasks[j];
                j--;
            }
            tasks[j + 1] = current;
        }
    }

    /// <summary>Insertion sort by ID (ascending). Needed before a binary search by ID. O(n^2).</summary>
    public static void InsertionSortById(List<TaskItem> tasks)
    {
        for (int i = 1; i < tasks.Count; i++)
        {
            TaskItem current = tasks[i];
            int j = i - 1;

            while (j >= 0 && tasks[j].Id > current.Id)
            {
                tasks[j + 1] = tasks[j];
                j--;
            }
            tasks[j + 1] = current;
        }
    }

    /// <summary>Built-in List.Sort by priority (same ordering rule as the manual version). O(n log n).</summary>
    public static void BuiltInSortByPriority(List<TaskItem> tasks)
    {
        tasks.Sort((a, b) =>
        {
            int byPriority = b.Priority.CompareTo(a.Priority);
            if (byPriority != 0)
            {
                return byPriority;
            }
            int byDate = a.DueDate.CompareTo(b.DueDate);
            return byDate != 0 ? byDate : a.Id.CompareTo(b.Id);
        });
    }

    /// <summary>Built-in List.Sort by due date (same ordering rule as the manual version). O(n log n).</summary>
    public static void BuiltInSortByDueDate(List<TaskItem> tasks)
    {
        tasks.Sort((a, b) =>
        {
            int byDate = a.DueDate.CompareTo(b.DueDate);
            if (byDate != 0)
            {
                return byDate;
            }
            int byPriority = b.Priority.CompareTo(a.Priority);
            return byPriority != 0 ? byPriority : a.Id.CompareTo(b.Id);
        });
    }

    // True when 'left' should be placed AFTER 'right' in a "High priority first" ordering.
    private static bool ShouldComePriorityAfter(TaskItem left, TaskItem right)
    {
        if (left.Priority != right.Priority)
        {
            return left.Priority < right.Priority;
        }
        if (left.DueDate != right.DueDate)
        {
            return left.DueDate > right.DueDate;
        }
        return left.Id > right.Id;
    }

    // True when 'left' should be placed AFTER 'right' in an "earliest due date first" ordering.
    private static bool ShouldComeDateAfter(TaskItem left, TaskItem right)
    {
        if (left.DueDate != right.DueDate)
        {
            return left.DueDate > right.DueDate;
        }
        if (left.Priority != right.Priority)
        {
            return left.Priority < right.Priority;
        }
        return left.Id > right.Id;
    }
}
