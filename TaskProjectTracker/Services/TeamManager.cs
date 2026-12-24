using TaskProjectTracker.Exceptions;
using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Models;
using TaskProjectTracker.Patterns;
using TaskProjectTracker.Reports;

namespace TaskProjectTracker.Services;

/// <summary>Manages the List&lt;Project&gt; and calculates project progress from the tasks.</summary>
public class ProjectManager
{
    private readonly List<Project> _projects = new List<Project>();
    private readonly IDataStore<Project> _store;
    private readonly Logger _logger = Logger.GetInstance();

    public bool AutoSave { get; set; } = true;

    public string? LoadWarning => _store.LastLoadWarning;

    public ProjectManager(IDataStore<Project> store)
    {
        _store = store;
    }

    public void Load()
    {
        _projects.Clear();
        foreach (Project project in _store.Load())
        {
            if (project.Id > 0 && !string.IsNullOrWhiteSpace(project.Name) && FindById(project.Id) == null)
            {
                _projects.Add(project);
            }
            else
            {
                _logger.LogWarning("Skipped an invalid or duplicate project record while loading.");
            }
        }
    }

    public void Save()
    {
        _store.Save(_projects);
    }

    public List<Project> GetAll()
    {
        return new List<Project>(_projects);
    }

    public int GetNextId()
    {
        int highest = 0;
        foreach (Project project in _projects)
        {
            if (project.Id > highest)
            {
                highest = project.Id;
            }
        }
        return highest + 1;
    }

    public Project? FindById(int id)
    {
        foreach (Project project in _projects)
        {
            if (project.Id == id)
            {
                return project;
            }
        }
        return null;
    }

    public Project GetById(int id)
    {
        Project? project = FindById(id);
        if (project == null)
        {
            throw new EntityNotFoundException("project", id);
        }
        return project;
    }

    /// <summary>Returns the project name, or "-" when the task has no project (ID 0) or the project is unknown.</summary>
    public string GetNameOrDash(int projectId)
    {
        Project? project = FindById(projectId);
        return project == null ? "-" : project.Name;
    }

    public Project AddProject(Project project)
    {
        if (FindById(project.Id) != null)
        {
            throw new DuplicateIdException("project", project.Id);
        }
        _projects.Add(project);
        _logger.Log($"Project created: #{project.Id} \"{project.Name}\".");
        if (AutoSave)
        {
            Save();
        }
        return project;
    }

    /// <summary>Method overloading: creates a project with the next free ID.</summary>
    public Project AddProject(string name, string description, DateTime deadline)
    {
        return AddProject(new Project(GetNextId(), name, description, deadline));
    }

    /// <summary>A project that still has tasks cannot be deleted (protects the task data).</summary>
    public void DeleteProject(int id, TaskManager tasks)
    {
        Project project = GetById(id);
        int taskCount = tasks.GetTasksForProject(id).Count;
        if (taskCount > 0)
        {
            throw new InvalidTaskDataException(
                $"Project \"{project.Name}\" still has {taskCount} task(s). Move or delete them first.");
        }
        _projects.Remove(project);
        _logger.Log($"Project deleted: #{project.Id} \"{project.Name}\".");
        if (AutoSave)
        {
            Save();
        }
    }

    public ProjectSummary GetProgress(Project project, TaskManager tasks)
    {
        List<TaskItem> projectTasks = tasks.GetTasksForProject(project.Id);
        int done = 0;
        foreach (TaskItem task in projectTasks)
        {
            if (task.Status == WorkStatus.Done)
            {
                done++;
            }
        }
        return new ProjectSummary(project.Id, project.Name, projectTasks.Count, done);
    }

    public List<ProjectSummary> GetAllProgress(TaskManager tasks)
    {
        List<ProjectSummary> summaries = new List<ProjectSummary>();
        foreach (Project project in _projects)
        {
            summaries.Add(GetProgress(project, tasks));
        }
        return summaries;
    }
}
