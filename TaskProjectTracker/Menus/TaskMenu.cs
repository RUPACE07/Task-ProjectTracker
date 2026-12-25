using System.Diagnostics;
using TaskProjectTracker.Exceptions;
using TaskProjectTracker.Models;
using TaskProjectTracker.Services;
using TaskProjectTracker.Utilities;

namespace TaskProjectTracker.Menus;

/// <summary>Console screens for everything to do with tasks.</summary>
public class TaskMenu
{
    private readonly TaskManager _tasks;
    private readonly ProjectManager _projects;
    private readonly UserManager _users;

    public TaskMenu(TaskManager tasks, ProjectManager projects, UserManager users)
    {
        _tasks = tasks;
        _projects = projects;
        _users = users;
    }

    // ---------- create / view ----------

    public void CreateTask()
    {
        ConsoleUI.Header("CREATE NEW TASK");
        int? manualId = InputValidator.ReadOptionalInt($"Task ID (press Enter for automatic ID {_tasks.GetNextId()}): ");
        string title = InputValidator.ReadRequired("Title: ");
        string description = InputValidator.ReadOptional("Description (optional): ");
        DateTime dueDate = InputValidator.ReadDate("Due date (yyyy-MM-dd): ");
        if (dueDate < DateTime.Today)
        {
            ConsoleUI.Warning("That date is in the past, so the task will be overdue.");
        }
        Priority priority = InputValidator.ReadPriority("Priority (1=Low, 2=Medium, 3=High): ");
        string assignee = AskForAssignee("Assignee (Enter for Unassigned): ");
        int? projectId = AskForProject();

        TaskItem task;
        if (manualId.HasValue)
        {
            task = _tasks.AddTask(new TaskItem(manualId.Value, title, description, dueDate, priority, assignee));
        }
        else
        {
            task = _tasks.AddTask(title, description, dueDate, priority, assignee);
        }

        if (projectId.HasValue)
        {
            _tasks.AssignToProject(task.Id, projectId.Value);
        }
        ConsoleUI.Success($"Task #{task.Id} \"{task.Title}\" was created and saved.");
    }

    public void ViewAll()
    {
        ConsoleUI.Header("ALL TASKS");
        ConsoleUI.PrintTasks(_tasks.GetAll(), _projects);
    }

    // ---------- search ----------

    public void SearchMenu()
    {
        bool back = false;
        while (!back)
        {
            ConsoleUI.Header("SEARCH TASKS");
            Console.WriteLine("1. By ID (linear search)");
            Console.WriteLine("2. By ID (binary search)");
            Console.WriteLine("3. By title keyword");
            Console.WriteLine("4. By assignee");
            Console.WriteLine("5. By status");
            Console.WriteLine("0. Back");

            switch (InputValidator.ReadOptional("Choose an option: "))
            {
                case "1": ErrorHandler.Try(SearchByIdLinear); break;
                case "2": ErrorHandler.Try(SearchByIdBinary); break;
                case "3": ErrorHandler.Try(SearchByTitle); break;
                case "4": ErrorHandler.Try(SearchByAssignee); break;
                case "5": ErrorHandler.Try(SearchByStatus); break;
                case "0": back = true; break;
                default: ConsoleUI.Error("Invalid choice. Please enter a number from 0 to 5."); break;
            }
        }
    }

    private void SearchByIdLinear()
    {
        int id = InputValidator.ReadInt("Task ID to find: ");
        ShowSearchResult(_tasks.Search(id), $"No task with ID {id} was found.");
    }

    private void SearchByIdBinary()
    {
        int id = InputValidator.ReadInt("Task ID to find: ");
        TaskItem? found = _tasks.BinarySearchById(id);
        Console.WriteLine("(The list is first sorted by ID, then halved repeatedly - O(log n) search.)");
        ShowSearchResult(found == null ? new List<TaskItem>() : new List<TaskItem> { found },
            $"No task with ID {id} was found.");
    }

    private void SearchByTitle()
    {
        string keyword = InputValidator.ReadRequired("Title keyword: ");
        ShowSearchResult(_tasks.Search(keyword), $"No task title contains \"{keyword}\".");
    }

    private void SearchByAssignee()
    {
        string name = InputValidator.ReadRequired("Assignee name: ");
        ShowSearchResult(_tasks.SearchByAssignee(name), $"No tasks are assigned to \"{name}\".");
    }

    private void SearchByStatus()
    {
        WorkStatus status = InputValidator.ReadStatus("Status (1=To Do, 2=In Progress, 3=Done): ");
        ShowSearchResult(_tasks.Search(status), "No tasks have that status.");
    }

    private void ShowSearchResult(List<TaskItem> results, string notFoundMessage)
    {
        if (results.Count == 0)
        {
            ConsoleUI.Warning(notFoundMessage);
            return;
        }
        ConsoleUI.PrintTasks(results, _projects);
    }

    // ---------- update ----------

    public void UpdateMenu()
    {
        bool back = false;
        while (!back)
        {
            ConsoleUI.Header("UPDATE TASK");
            Console.WriteLine("1. Edit all details");
            Console.WriteLine("2. Change priority");
            Console.WriteLine("3. Change deadline");
            Console.WriteLine("4. Reassign task");
            Console.WriteLine("0. Back");

            switch (InputValidator.ReadOptional("Choose an option: "))
            {
                case "1": ErrorHandler.Try(EditDetails); break;
                case "2": ErrorHandler.Try(ChangePriority); break;
                case "3": ErrorHandler.Try(ChangeDeadline); break;
                case "4": ErrorHandler.Try(Reassign); break;
                case "0": back = true; break;
                default: ConsoleUI.Error("Invalid choice. Please enter a number from 0 to 4."); break;
            }
        }
    }

    private void EditDetails()
    {
        TaskItem task = _tasks.GetById(InputValidator.ReadInt("ID of the task to edit: "));
        ConsoleUI.PrintTaskDetails(task, _projects);
        Console.WriteLine("Press Enter to keep the current value.");

        string title = InputValidator.ReadOptional($"Title [{task.Title}]: ");
        string description = InputValidator.ReadOptional($"Description [{task.Description}]: ");
        DateTime? dueDate = InputValidator.ReadOptionalDate($"Due date [{task.DueDate:yyyy-MM-dd}]: ");
        Priority? priority = InputValidator.ReadOptionalPriority($"Priority 1/2/3 [{task.Priority}]: ");
        string assignee = InputValidator.ReadOptional($"Assignee [{task.Assignee}]: ");

        _tasks.UpdateTask(task.Id,
            title.Length > 0 ? title : task.Title,
            description.Length > 0 ? description : task.Description,
            dueDate ?? task.DueDate,
            priority ?? task.Priority,
            assignee.Length > 0 ? assignee : task.Assignee);
        ConsoleUI.Success($"Task #{task.Id} was updated and saved.");
    }

    private void ChangePriority()
    {
        int id = InputValidator.ReadInt("Task ID: ");
        Priority priority = InputValidator.ReadPriority("New priority (1=Low, 2=Medium, 3=High): ");
        _tasks.ChangePriority(id, priority);
        ConsoleUI.Success($"Task #{id} priority is now {priority}.");
    }

    private void ChangeDeadline()
    {
        int id = InputValidator.ReadInt("Task ID: ");
        DateTime date = InputValidator.ReadDate("New due date (yyyy-MM-dd): ");
        _tasks.ChangeDueDate(id, date);
        ConsoleUI.Success($"Task #{id} is now due on {date:yyyy-MM-dd}.");
    }

    private void Reassign()
    {
        TaskItem task = _tasks.GetById(InputValidator.ReadInt("Task ID: "));
        string assignee = AskForAssignee($"New assignee (currently {task.Assignee}): ");
        _tasks.UpdateTask(task.Id, task.Title, task.Description, task.DueDate, task.Priority, assignee);
        ConsoleUI.Success($"Task #{task.Id} is now assigned to {task.Assignee}.");
    }

    // ---------- delete / status ----------

    public void DeleteTask()
    {
        ConsoleUI.Header("DELETE TASK");
        TaskItem task = _tasks.GetById(InputValidator.ReadInt("ID of the task to delete: "));
        ConsoleUI.PrintTaskDetails(task, _projects);

        if (!InputValidator.ReadConfirmation($"Really delete task #{task.Id}?"))
        {
            ConsoleUI.Info("Delete cancelled. Nothing was changed.");
            return;
        }
        _tasks.DeleteTask(task.Id);
        ConsoleUI.Success($"Task #{task.Id} was deleted.");
    }

    public void ChangeStatus()
    {
        ConsoleUI.Header("CHANGE TASK STATUS");
        TaskItem task = _tasks.GetById(InputValidator.ReadInt("Task ID: "));
        Console.WriteLine($"Task #{task.Id} \"{task.Title}\" is currently: {ConsoleUI.StatusText(task.Status)}");
        WorkStatus newStatus = InputValidator.ReadStatus("New status (1=To Do, 2=In Progress, 3=Done): ");
        _tasks.ChangeStatus(task.Id, newStatus);
        ConsoleUI.Success($"Task #{task.Id} status changed to {ConsoleUI.StatusText(newStatus)}.");
    }

    // ---------- sort ----------

    public void SortMenu()
    {
        bool back = false;
        while (!back)
        {
            ConsoleUI.Header("SORT TASKS");
            Console.WriteLine("1. By priority (High first) - manual bubble sort");
            Console.WriteLine("2. By due date (earliest first) - manual insertion sort");
            Console.WriteLine("3. Compare manual sorts with built-in List.Sort");
            Console.WriteLine("0. Back");

            switch (InputValidator.ReadOptional("Choose an option: "))
            {
                case "1":
                    ErrorHandler.Try(() => ConsoleUI.PrintTasks(_tasks.GetSortedByPriority(), _projects));
                    break;
                case "2":
                    ErrorHandler.Try(() => ConsoleUI.PrintTasks(_tasks.GetSortedByDueDate(), _projects));
                    break;
                case "3": ErrorHandler.Try(CompareSorts); break;
                case "0": back = true; break;
                default: ConsoleUI.Error("Invalid choice. Please enter a number from 0 to 3."); break;
            }
        }
    }

    // Runs each sort many times on copies of the real task list and reports the time taken.
    private void CompareSorts()
    {
        const int Runs = 2000;
        List<TaskItem> manualResult = _tasks.GetSortedByPriority();
        List<TaskItem> builtInResult = _tasks.GetSortedByPriorityBuiltIn();

        Stopwatch watch = Stopwatch.StartNew();
        for (int i = 0; i < Runs; i++)
        {
            List<TaskItem> copy = _tasks.GetAll();
            SortService.BubbleSortByPriority(copy);
        }
        watch.Stop();
        double manualMs = watch.Elapsed.TotalMilliseconds;

        watch.Restart();
        for (int i = 0; i < Runs; i++)
        {
            List<TaskItem> copy = _tasks.GetAll();
            SortService.BuiltInSortByPriority(copy);
        }
        watch.Stop();
        double builtInMs = watch.Elapsed.TotalMilliseconds;

        bool same = manualResult.Count == builtInResult.Count;
        for (int i = 0; same && i < manualResult.Count; i++)
        {
            same = manualResult[i].Id == builtInResult[i].Id;
        }

        Console.WriteLine($"Tasks sorted: {manualResult.Count}  |  Runs of each sort: {Runs}");
        Console.WriteLine($"Manual bubble sort  O(n^2):     {manualMs:F2} ms");
        Console.WriteLine($"Built-in List.Sort  O(n log n): {builtInMs:F2} ms");
        Console.WriteLine($"Both methods give the same order: {(same ? "Yes" : "No")}");
        Console.WriteLine("(With very few tasks the difference is tiny; it grows quickly as the list gets bigger.)");
    }

    // ---------- filter ----------

    public void FilterMenu()
    {
        bool back = false;
        while (!back)
        {
            ConsoleUI.Header("FILTER TASKS");
            Console.WriteLine("1. By status");
            Console.WriteLine("2. By priority");
            Console.WriteLine("3. By assigned person");
            Console.WriteLine("4. By project");
            Console.WriteLine("0. Back");

            switch (InputValidator.ReadOptional("Choose an option: "))
            {
                case "1":
                    ErrorHandler.Try(() =>
                    {
                        WorkStatus status = InputValidator.ReadStatus("Status (1=To Do, 2=In Progress, 3=Done): ");
                        ConsoleUI.PrintTasks(_tasks.FilterByStatus(status), _projects);
                    });
                    break;
                case "2":
                    ErrorHandler.Try(() =>
                    {
                        Priority priority = InputValidator.ReadPriority("Priority (1=Low, 2=Medium, 3=High): ");
                        ConsoleUI.PrintTasks(_tasks.FilterByPriority(priority), _projects);
                    });
                    break;
                case "3": ErrorHandler.Try(SearchByAssignee); break;
                case "4":
                    ErrorHandler.Try(() =>
                    {
                        int projectId = InputValidator.ReadInt("Project ID: ");
                        _projects.GetById(projectId);
                        ConsoleUI.PrintTasks(_tasks.GetTasksForProject(projectId), _projects);
                    });
                    break;
                case "0": back = true; break;
                default: ConsoleUI.Error("Invalid choice. Please enter a number from 0 to 4."); break;
            }
        }
    }

    // ---------- overdue / upcoming ----------

    public void ShowOverdue()
    {
        ConsoleUI.Header("OVERDUE TASKS");
        List<TaskItem> overdue = _tasks.GetOverdue(DateTime.Now);
        ConsoleUI.PrintTasks(overdue, _projects);
        foreach (TaskItem task in overdue)
        {
            Console.WriteLine($"  #{task.Id} is {-task.DaysUntilDue(DateTime.Now)} day(s) overdue.");
        }
    }

    public void ShowUpcoming()
    {
        ConsoleUI.Header("UPCOMING DEADLINES");
        int days = InputValidator.ReadOptionalInt("Look ahead how many days? (Enter for 7): ") ?? 7;
        List<TaskItem> upcoming = _tasks.GetUpcoming(DateTime.Now, days);
        ConsoleUI.PrintTasks(upcoming, _projects);
        foreach (TaskItem task in upcoming)
        {
            int left = task.DaysUntilDue(DateTime.Now);
            Console.WriteLine($"  #{task.Id} is {(left == 0 ? "due today" : $"due in {left} day(s)")}.");
        }
    }

    // ---------- helpers ----------

    private string AskForAssignee(string prompt)
    {
        List<User> members = _users.GetAll();
        if (members.Count > 0)
        {
            Console.WriteLine("Team members: " + string.Join(", ", members.ConvertAll(m => m.Name)));
        }
        return InputValidator.ReadOptional(prompt);
    }

    private int? AskForProject()
    {
        int? projectId = InputValidator.ReadOptionalInt("Project ID (Enter for none): ");
        if (projectId.HasValue)
        {
            _projects.GetById(projectId.Value); // throws EntityNotFoundException if it does not exist
        }
        return projectId;
    }
}
