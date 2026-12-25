using TaskProjectTracker.Models;
using TaskProjectTracker.Services;
using TaskProjectTracker.Utilities;

namespace TaskProjectTracker.Menus;

/// <summary>Console screens for managing team members.</summary>
public class TeamMenu
{
    private readonly UserManager _users;
    private readonly TaskManager _tasks;
    private readonly ProjectManager _projects;

    public TeamMenu(UserManager users, TaskManager tasks, ProjectManager projects)
    {
        _users = users;
        _tasks = tasks;
        _projects = projects;
    }

    public void Run()
    {
        bool back = false;
        while (!back)
        {
            ConsoleUI.Header("MANAGE TEAM MEMBERS");
            Console.WriteLine("1. Add team member");
            Console.WriteLine("2. List team members");
            Console.WriteLine("3. View tasks assigned to a member");
            Console.WriteLine("0. Back");

            switch (InputValidator.ReadOptional("Choose an option: "))
            {
                case "1": ErrorHandler.Try(AddMember); break;
                case "2": ErrorHandler.Try(ListMembers); break;
                case "3": ErrorHandler.Try(ViewMemberTasks); break;
                case "0": back = true; break;
                default: ConsoleUI.Error("Invalid choice. Please enter a number from 0 to 3."); break;
            }
        }
    }

    private void AddMember()
    {
        string name = InputValidator.ReadRequired("Name: ");
        string email = InputValidator.ReadOptional("E-mail (optional): ");
        User user = _users.AddUser(name, email);
        ConsoleUI.Success($"Team member #{user.Id} {user.Name} was added and saved.");
    }

    private void ListMembers()
    {
        List<User> members = _users.GetAll();
        if (members.Count == 0)
        {
            ConsoleUI.Info("There are no team members yet.");
            return;
        }
        foreach (User member in members)
        {
            Console.WriteLine(member.Describe());
        }
    }

    private void ViewMemberTasks()
    {
        string name = InputValidator.ReadRequired("Team member name: ");
        ConsoleUI.PrintTasks(_tasks.SearchByAssignee(name), _projects);
    }
}
