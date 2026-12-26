using TaskProjectTracker.Exceptions;
using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Models;
using TaskProjectTracker.Patterns;
using TaskProjectTracker.Reports;
using TaskProjectTracker.Services;

namespace TaskProjectTracker.Tests;

[TestClass]
public sealed class ReportAndProjectTests
{
    private string _folder = "";
    private TaskManager _tasks = null!;
    private ProjectManager _projects = null!;

    [TestInitialize]
    public void Setup()
    {
        _folder = TestHelper.CreateTempFolder();
        _tasks = new TaskManager(new InMemoryStore<TaskItem>(), new TaskEventPublisher());
        _projects = new ProjectManager(new InMemoryStore<Project>());
    }

    [TestCleanup]
    public void Cleanup()
    {
        TestHelper.DeleteFolder(_folder);
    }

    // ---------- Factory pattern ----------

    [TestMethod]
    public void Factory_TxtAndCsv_ReturnTheMatchingExporter()
    {
        IReportExporter txt = ReportExporterFactory.Create("TXT");
        IReportExporter csv = ReportExporterFactory.Create("csv");

        Assert.IsTrue(txt is TxtReportExporter);
        Assert.IsTrue(csv is CsvReportExporter);
        Assert.AreEqual("txt", txt.FileExtension);
        Assert.AreEqual("csv", csv.FileExtension);
    }

    [TestMethod]
    public void Factory_UnknownFormat_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => ReportExporterFactory.Create("pdf"));
    }

    // ---------- reports ----------

    [TestMethod]
    public void Generate_TxtReport_ContainsOverdueAndUpcomingTasks()
    {
        _tasks.AddTask(TestHelper.MakeTask(1, "Late task", -3));
        _tasks.AddTask(TestHelper.MakeTask(2, "Soon task", 2));
        _tasks.AddTask(TestHelper.MakeTask(3, "Far away task", 40));
        ReportGenerator generator = new ReportGenerator(_tasks, _projects);

        string path = generator.Generate("txt", 7, _folder);

        Assert.IsTrue(File.Exists(path));
        string text = File.ReadAllText(path);
        Assert.IsTrue(text.Contains("OVERDUE TASKS"));
        Assert.IsTrue(text.Contains("Late task"));
        Assert.IsTrue(text.Contains("Soon task"));
        Assert.IsFalse(text.Contains("Far away task"));
    }

    [TestMethod]
    public void Generate_CsvReport_QuotesTitlesContainingCommas()
    {
        _tasks.AddTask(TestHelper.MakeTask(1, "Fix bug, then test", -1));
        ReportGenerator generator = new ReportGenerator(_tasks, _projects);

        string path = generator.Generate("csv", 7, _folder);

        string text = File.ReadAllText(path);
        Assert.IsTrue(path.EndsWith(".csv"));
        Assert.IsTrue(text.Contains("\"Fix bug, then test\""));
    }

    [TestMethod]
    public void Generate_NegativeDays_ThrowsInvalidTaskDataException()
    {
        ReportGenerator generator = new ReportGenerator(_tasks, _projects);

        Assert.Throws<InvalidTaskDataException>(() => generator.Generate("txt", -1, _folder));
    }

    // ---------- projects ----------

    [TestMethod]
    public void GetProgress_CountsDoneTasksAsPercentage()
    {
        _projects.AddProject(new Project(1, "Website", "", DateTime.Today.AddDays(30)));
        TaskItem done = TestHelper.MakeTask(1, "Done task", 1, status: WorkStatus.Done);
        TaskItem open = TestHelper.MakeTask(2, "Open task", 2);
        done.ProjectId = 1;
        open.ProjectId = 1;
        _tasks.AddTask(done);
        _tasks.AddTask(open);

        ProjectSummary summary = _projects.GetProgress(_projects.GetById(1), _tasks);

        Assert.AreEqual(2, summary.TotalTasks);
        Assert.AreEqual(1, summary.DoneTasks);
        Assert.AreEqual(50.0, summary.PercentComplete);
    }

    [TestMethod]
    public void GetProgress_ProjectWithoutTasks_IsZeroPercent()
    {
        _projects.AddProject(new Project(1, "Empty", "", DateTime.Today.AddDays(30)));

        ProjectSummary summary = _projects.GetProgress(_projects.GetById(1), _tasks);

        Assert.AreEqual(0.0, summary.PercentComplete);
    }

    [TestMethod]
    public void AddProject_DuplicateId_ThrowsDuplicateIdException()
    {
        _projects.AddProject(new Project(1, "First", "", DateTime.Today));

        Assert.Throws<DuplicateIdException>(() => _projects.AddProject(new Project(1, "Second", "", DateTime.Today)));
    }

    [TestMethod]
    public void DeleteProject_WithTasks_ThrowsAndKeepsProject()
    {
        _projects.AddProject(new Project(1, "Busy project", "", DateTime.Today.AddDays(30)));
        TaskItem task = TestHelper.MakeTask(1, "Belongs to project", 1);
        task.ProjectId = 1;
        _tasks.AddTask(task);

        Assert.Throws<InvalidTaskDataException>(() => _projects.DeleteProject(1, _tasks));
        Assert.IsNotNull(_projects.FindById(1));
    }

    // ---------- Observer pattern ----------

    [TestMethod]
    public void Publisher_NotifiesEveryRegisteredObserver_AndStopsAfterUnregister()
    {
        TaskEventPublisher publisher = new TaskEventPublisher();
        RecordingObserver first = new RecordingObserver();
        RecordingObserver second = new RecordingObserver();
        publisher.Register(first);
        publisher.Register(second);
        TaskItem task = TestHelper.MakeTask(1, "Task", 1);

        publisher.Notify(TaskEvents.Created, task, "created");
        publisher.Unregister(second);
        publisher.Notify(TaskEvents.Updated, task, "updated");

        Assert.AreEqual(2, first.Events.Count);
        Assert.AreEqual(1, second.Events.Count);
    }

    // ---------- Singleton pattern ----------

    [TestMethod]
    public void Logger_GetInstance_AlwaysReturnsTheSameObject_AndWritesToFile()
    {
        Logger a = Logger.GetInstance();
        Logger b = Logger.GetInstance();

        a.Log("unit test message");

        Assert.IsTrue(ReferenceEquals(a, b));
        string content = File.ReadAllText(a.LogFilePath);
        Assert.IsTrue(content.Contains("unit test message"));
        Assert.IsTrue(content.Contains("[INFO]"));
    }
}
