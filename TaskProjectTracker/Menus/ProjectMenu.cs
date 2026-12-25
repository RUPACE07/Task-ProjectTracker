using TaskProjectTracker.Models;
using TaskProjectTracker.Reports;
using TaskProjectTracker.Services;
using TaskProjectTracker.Utilities;

namespace TaskProjectTracker.Menus;

/// <summary>Console screens for managing projects.</summary>
public class ProjectMenu
{
    private readonly ProjectManager _projects;
    private readonly TaskManager _tasks;

    public ProjectMenu(ProjectManager projects, TaskManager tasks)
    {
        _projects = projects;
        _tasks = tasks;
    }

    public void Run()
    {
        bool back = false;
        while (!back)
        {
            ConsoleUI.Header("MANAGE PROJECTS");
            Console.WriteLine("1. Create project");
            Console.WriteLine("2. List projects");
            Console.WriteLine("3. Project progress");
            Console.WriteLine("4. Assign a task to a project");
            Console.WriteLine("5. View tasks in a project");
            Console.WriteLine("6. Delete project");
            Console.WriteLine("0. Back");

            switch (InputValidator.ReadOptional("Choose an option: "))
            {
                case "1": ErrorHandler.Try(CreateProject); break;
                case "2": ErrorHandler.Try(ListProjects); break;
                case "3": ErrorHandler.Try(ShowProgress); break;
                case "4": ErrorHandler.Try(AssignTask); break;
                case "5": ErrorHandler.Try(ViewProjectTasks); break;
                case "6": ErrorHandler.Try(DeleteProject); break;
                case "0": back = true; break;
                default: ConsoleUI.Error("Invalid choice. Please enter a number from 0 to 6."); break;
            }
        }
    }

    private void CreateProject()
    {
        string name = InputValidator.ReadRequired("Project name: ");
        string description = InputValidator.ReadOptional("Description (optional): ");
        DateTime deadline = InputValidator.ReadDate("Project deadline (yyyy-MM-dd): ");
        Project project = _projects.AddProject(name, description, deadline);
        ConsoleUI.Success($"Project #{project.Id} \"{project.Name}\" was created and saved.");
    }

    private void ListProjects()
    {
        List<Project> projects = _projects.GetAll();
        if (projects.Count == 0)
        {
            ConsoleUI.Info("There are no projects yet.");
            return;
        }
        foreach (Project project in projects)
        {
            Console.WriteLine(project.Describe());
        }
    }

    private void ShowProgress()
    {
        List<ProjectSummary> summaries = _projects.GetAllProgress(_tasks);
        if (summaries.Count == 0)
        {
            ConsoleUI.Info("There are no projects yet.");
            return;
        }
        foreach (ProjectSummary summary in summaries)
        {
            Console.WriteLine($"#{summary.ProjectId} {summary.ProjectName}: {summary.DoneTasks}/{summary.TotalTasks} tasks done ({summary.PercentComplete}%)");
        }
    }

    private void AssignTask()
    {
        int taskId = InputValidator.ReadInt("Task ID: ");
        _tasks.GetById(taskId);
        int projectId = InputValidator.ReadInt("Project ID: ");
        Project project = _projects.GetById(projectId);
        _tasks.AssignToProject(taskId, projectId);
        ConsoleUI.Success($"Task #{taskId} now belongs to project \"{project.Name}\".");
    }

    private void ViewProjectTasks()
    {
        Project project = _projects.GetById(InputValidator.ReadInt("Project ID: "));
        Console.WriteLine(project.Describe());
        ConsoleUI.PrintTasks(_tasks.GetTasksForProject(project.Id), _projects);
    }

    private void DeleteProject()
    {
        Project project = _projects.GetById(InputValidator.ReadInt("Project ID to delete: "));
        if (!InputValidator.ReadConfirmation($"Really delete project \"{project.Name}\"?"))
        {
            ConsoleUI.Info("Delete cancelled. Nothing was changed.");
            return;
        }
        _projects.DeleteProject(project.Id, _tasks);
        ConsoleUI.Success($"Project \"{project.Name}\" was deleted.");
    }
}
