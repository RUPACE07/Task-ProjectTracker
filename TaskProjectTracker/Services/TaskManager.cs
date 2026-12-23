using TaskProjectTracker.Exceptions;
using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Models;
using TaskProjectTracker.Patterns;

namespace TaskProjectTracker.Services;

/// <summary>
/// Business logic for tasks: add, update, delete, search, sort, filter and statistics.
/// Tasks are kept in a List&lt;TaskItem&gt;. Storage is hidden behind IDataStore, and other parts of the
/// program are told about changes through the TaskEventPublisher (Observer pattern).
/// </summary>
public class TaskManager
{
    private readonly List<TaskItem> _tasks = new List<TaskItem>();
    private readonly IDataStore<TaskItem> _store;
    private readonly TaskEventPublisher _publisher;
    private readonly Logger _logger = Logger.GetInstance();

    /// <summary>When true, every change is saved to the data file immediately.</summary>
    public bool AutoSave { get; set; } = true;

    public int Count => _tasks.Count;

    public string? LoadWarning => _store.LastLoadWarning;

    public TaskManager(IDataStore<TaskItem> store, TaskEventPublisher publisher)
    {
        _store = store;
        _publisher = publisher;
    }

    // ---------- loading and saving ----------

    public void Load()
    {
        _tasks.Clear();
        foreach (TaskItem task in _store.Load())
        {
            try
            {
                task.Validate();
                if (FindById(task.Id) != null)
                {
                    _logger.LogWarning($"Skipped duplicate task ID {task.Id} while loading.");
                    continue;
                }
                _tasks.Add(task);
            }
            catch (InvalidTaskDataException ex)
            {
                _logger.LogError($"Skipped invalid task record while loading: {ex.Message}");
            }
        }
    }

    public void Save()
    {
        _store.Save(_tasks);
    }

    private void SaveIfAutoSave()
    {
        if (AutoSave)
        {
            Save();
        }
    }

    // ---------- create ----------

    /// <summary>Adds a task that already has an ID. Throws DuplicateIdException if the ID is taken.</summary>
    public TaskItem AddTask(TaskItem task)
    {
        task.Validate();
        if (FindById(task.Id) != null)
        {
            throw new DuplicateIdException("task", task.Id);
        }

        _tasks.Add(task);
        _publisher.Notify(TaskEvents.Created, task,
            $"created, due {task.DueDate:yyyy-MM-dd}, priority {task.Priority}, assignee {task.Assignee}");
        SaveIfAutoSave();
        return task;
    }

    /// <summary>Method overloading: creates a task and gives it the next free ID automatically.</summary>
    public TaskItem AddTask(string title, string description, DateTime dueDate, Priority priority, string assignee)
    {
        TaskItem task = new TaskItem(GetNextId(), title, description, dueDate, priority, assignee);
        return AddTask(task);
    }

    public int GetNextId()
    {
        int highest = 0;
        foreach (TaskItem task in _tasks)
        {
            if (task.Id > highest)
            {
                highest = task.Id;
            }
        }
        return highest + 1;
    }

    // ---------- read ----------

    /// <summary>Returns a copy of the list so outside code cannot change the original (encapsulation).</summary>
    public List<TaskItem> GetAll()
    {
        return new List<TaskItem>(_tasks);
    }

    public TaskItem? FindById(int id)
    {
        return SearchService.LinearSearchById(_tasks, id);
    }

    /// <summary>Like FindById but throws EntityNotFoundException when the task does not exist.</summary>
    public TaskItem GetById(int id)
    {
        TaskItem? task = FindById(id);
        if (task == null)
        {
            throw new EntityNotFoundException("task", id);
        }
        return task;
    }

    // ---------- search (method overloading: three ways to call Search) ----------

    public List<TaskItem> Search(int id)
    {
        List<TaskItem> result = new List<TaskItem>();
        TaskItem? found = SearchService.LinearSearchById(_tasks, id);
        if (found != null)
        {
            result.Add(found);
        }
        _logger.Log($"Task search by ID {id}: {result.Count} result(s).");
        return result;
    }

    public List<TaskItem> Search(string keyword)
    {
        List<TaskItem> result = SearchService.LinearSearchByTitle(_tasks, keyword);
        _logger.Log($"Task search by title \"{keyword}\": {result.Count} result(s).");
        return result;
    }

    public List<TaskItem> Search(WorkStatus status)
    {
        List<TaskItem> result = FilterByStatus(status);
        _logger.Log($"Task search by status {status}: {result.Count} result(s).");
        return result;
    }

    public List<TaskItem> SearchByAssignee(string name)
    {
        List<TaskItem> result = SearchService.LinearSearchByAssignee(_tasks, name);
        _logger.Log($"Task search by assignee \"{name}\": {result.Count} result(s).");
        return result;
    }

    /// <summary>Sorts a copy by ID, then uses binary search. Returns null if not found.</summary>
    public TaskItem? BinarySearchById(int id)
    {
        List<TaskItem> sortedById = GetAll();
        SortService.InsertionSortById(sortedById);
        TaskItem? found = SearchService.BinarySearchById(sortedById, id);
        _logger.Log($"Binary search by ID {id}: {(found != null ? "found" : "not found")}.");
        return found;
    }

    // ---------- update ----------

    /// <summary>Replaces title, description, due date, priority and assignee. Nothing changes if any value is invalid.</summary>
    public TaskItem UpdateTask(int id, string title, string description, DateTime dueDate, Priority priority, string assignee)
    {
        TaskItem task = GetById(id);

        // Building a new TaskItem first checks every value before we touch the real task.
        TaskItem checkedValues = new TaskItem(id, title, description, dueDate, priority, assignee);

        task.Title = checkedValues.Title;
        task.Description = checkedValues.Description;
        task.DueDate = checkedValues.DueDate;
        task.Priority = checkedValues.Priority;
        task.Assignee = checkedValues.Assignee;

        _publisher.Notify(TaskEvents.Updated, task, "details updated");
        SaveIfAutoSave();
        return task;
    }

    public void ChangeStatus(int id, WorkStatus newStatus)
    {
        TaskItem task = GetById(id);
        WorkStatus oldStatus = task.Status;
        task.ChangeStatus(newStatus);
        _publisher.Notify(TaskEvents.StatusChanged, task, $"status changed from {oldStatus} to {newStatus}");
        SaveIfAutoSave();
    }

    public void ChangePriority(int id, Priority newPriority)
    {
        TaskItem task = GetById(id);
        Priority oldPriority = task.Priority;
        task.Priority = newPriority;
        _publisher.Notify(TaskEvents.Updated, task, $"priority changed from {oldPriority} to {newPriority}");
        SaveIfAutoSave();
    }

    public void ChangeDueDate(int id, DateTime newDueDate)
    {
        TaskItem task = GetById(id);
        DateTime oldDate = task.DueDate;
        task.DueDate = newDueDate;
        _publisher.Notify(TaskEvents.Updated, task,
            $"due date changed from {oldDate:yyyy-MM-dd} to {task.DueDate:yyyy-MM-dd}");
        SaveIfAutoSave();
    }

    public void AssignToProject(int taskId, int projectId)
    {
        TaskItem task = GetById(taskId);
        task.ProjectId = projectId;
        _publisher.Notify(TaskEvents.Updated, task,
            projectId == 0 ? "removed from project" : $"assigned to project {projectId}");
        SaveIfAutoSave();
    }

    // ---------- delete ----------

    public TaskItem DeleteTask(int id)
    {
        TaskItem task = GetById(id);
        _tasks.Remove(task);
        _publisher.Notify(TaskEvents.Deleted, task, "deleted");
        SaveIfAutoSave();
        return task;
    }

    // ---------- filters ----------

    public List<TaskItem> FilterByStatus(WorkStatus status)
    {
        List<TaskItem> result = new List<TaskItem>();
        foreach (TaskItem task in _tasks)
        {
            if (task.Status == status)
            {
                result.Add(task);
            }
        }
        return result;
    }

    public List<TaskItem> FilterByPriority(Priority priority)
    {
        List<TaskItem> result = new List<TaskItem>();
        foreach (TaskItem task in _tasks)
        {
            if (task.Priority == priority)
            {
                result.Add(task);
            }
        }
        return result;
    }

    public List<TaskItem> GetTasksForProject(int projectId)
    {
        List<TaskItem> result = new List<TaskItem>();
        foreach (TaskItem task in _tasks)
        {
            if (task.ProjectId == projectId)
            {
                result.Add(task);
            }
        }
        return result;
    }

    public List<TaskItem> GetOverdue(DateTime today)
    {
        List<TaskItem> result = new List<TaskItem>();
        foreach (TaskItem task in _tasks)
        {
            if (task.IsOverdue(today))
            {
                result.Add(task);
            }
        }
        SortService.InsertionSortByDueDate(result);
        return result;
    }

    public List<TaskItem> GetUpcoming(DateTime today, int days)
    {
        List<TaskItem> result = new List<TaskItem>();
        foreach (TaskItem task in _tasks)
        {
            if (task.IsUpcoming(today, days))
            {
                result.Add(task);
            }
        }
        SortService.InsertionSortByDueDate(result);
        return result;
    }

    // ---------- sorting (each method sorts a COPY, so the stored order is not changed) ----------

    public List<TaskItem> GetSortedByPriority()
    {
        List<TaskItem> copy = GetAll();
        SortService.BubbleSortByPriority(copy);
        _logger.Log("Tasks sorted by priority (bubble sort).");
        return copy;
    }

    public List<TaskItem> GetSortedByDueDate()
    {
        List<TaskItem> copy = GetAll();
        SortService.InsertionSortByDueDate(copy);
        _logger.Log("Tasks sorted by due date (insertion sort).");
        return copy;
    }

    public List<TaskItem> GetSortedByPriorityBuiltIn()
    {
        List<TaskItem> copy = GetAll();
        SortService.BuiltInSortByPriority(copy);
        return copy;
    }

    public List<TaskItem> GetSortedByDueDateBuiltIn()
    {
        List<TaskItem> copy = GetAll();
        SortService.BuiltInSortByDueDate(copy);
        return copy;
    }

    // ---------- statistics (Dictionary: key = category, value = how many) ----------

    public Dictionary<WorkStatus, int> GetStatusCounts()
    {
        Dictionary<WorkStatus, int> counts = new Dictionary<WorkStatus, int>
        {
            { WorkStatus.ToDo, 0 },
            { WorkStatus.InProgress, 0 },
            { WorkStatus.Done, 0 }
        };
        foreach (TaskItem task in _tasks)
        {
            counts[task.Status]++;
        }
        return counts;
    }

    public Dictionary<Priority, int> GetPriorityCounts()
    {
        Dictionary<Priority, int> counts = new Dictionary<Priority, int>
        {
            { Priority.Low, 0 },
            { Priority.Medium, 0 },
            { Priority.High, 0 }
        };
        foreach (TaskItem task in _tasks)
        {
            counts[task.Priority]++;
        }
        return counts;
    }

    /// <summary>Number of tasks that are not Done, per assignee.</summary>
    public Dictionary<string, int> GetOpenWorkloadByAssignee()
    {
        Dictionary<string, int> workload = new Dictionary<string, int>();
        foreach (TaskItem task in _tasks)
        {
            if (task.Status == WorkStatus.Done)
            {
                continue;
            }
            if (workload.ContainsKey(task.Assignee))
            {
                workload[task.Assignee]++;
            }
            else
            {
                workload.Add(task.Assignee, 1);
            }
        }
        return workload;
    }
}
