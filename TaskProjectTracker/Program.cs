using TaskProjectTracker.Menus;
using TaskProjectTracker.Models;
using TaskProjectTracker.Patterns;
using TaskProjectTracker.Reports;
using TaskProjectTracker.Services;
using TaskProjectTracker.Utilities;

// Program.cs only starts the application and connects the main components.

Logger logger = Logger.GetInstance();
logger.Configure(AppPaths.LogFile);
logger.Log("Application started.");

// Observer pattern: register the observers that listen to task events.
TaskEventPublisher publisher = new TaskEventPublisher();
publisher.Register(new LoggingObserver());
publisher.Register(new ConsoleAlertObserver());

TaskManager taskManager = new TaskManager(new FileManager<TaskItem>(AppPaths.TasksFile), publisher);
ProjectManager projectManager = new ProjectManager(new FileManager<Project>(AppPaths.ProjectsFile));
UserManager userManager = new UserManager(new FileManager<User>(AppPaths.UsersFile));

taskManager.Load();
projectManager.Load();
userManager.Load();

MenuManager menu = new MenuManager(taskManager, projectManager, userManager,
    new ReportGenerator(taskManager, projectManager));
menu.Run();

logger.Log("Application finished.");
