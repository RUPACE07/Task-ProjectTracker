using TaskProjectTracker.Exceptions;
using TaskProjectTracker.Models;
using TaskProjectTracker.Patterns;
using TaskProjectTracker.Services;

namespace TaskProjectTracker.Tests;

[TestClass]
public sealed class TaskManagerTests
{
    private string _folder = "";
    private InMemoryStore<TaskItem> _store = new InMemoryStore<TaskItem>();
    private RecordingObserver _observer = new RecordingObserver();
    private TaskManager _manager = null!;

    [TestInitialize]
    public void Setup()
    {
        _folder = TestHelper.CreateTempFolder();
        _store = new InMemoryStore<TaskItem>();
        _observer = new RecordingObserver();
        TaskEventPublisher publisher = new TaskEventPublisher();
        publisher.Register(_observer);
        _manager = new TaskManager(_store, publisher);
    }

    [TestCleanup]
    public void Cleanup()
    {
        TestHelper.DeleteFolder(_folder);
    }

    [TestMethod]
    public void AddTask_ValidTask_IsStoredAndFindable()
    {
        _manager.AddTask(TestHelper.MakeTask(1, "Design page", 5));

        TaskItem? found = _manager.FindById(1);

        Assert.IsNotNull(found);
        Assert.AreEqual("Design page", found.Title);
        Assert.AreEqual(1, _manager.Count);
    }

    [TestMethod]
    public void AddTask_DuplicateId_ThrowsDuplicateIdException()
    {
        _manager.AddTask(TestHelper.MakeTask(1, "First", 5));

        Assert.Throws<DuplicateIdException>(() => _manager.AddTask(TestHelper.MakeTask(1, "Second", 6)));
        Assert.AreEqual(1, _manager.Count);
    }

    [TestMethod]
    public void AddTask_WithoutId_UsesNextFreeId()
    {
        _manager.AddTask(TestHelper.MakeTask(4, "Existing", 5));

        TaskItem created = _manager.AddTask("New task", "", DateTime.Today.AddDays(2), Priority.Low, "Bob");

        Assert.AreEqual(5, created.Id);
    }

    [TestMethod]
    public void AddTask_WithAutoSave_SavesToStore()
    {
        _manager.AddTask(TestHelper.MakeTask(1, "Saved task", 5));

        Assert.AreEqual(1, _store.SaveCount);
        Assert.AreEqual(1, _store.Items.Count);
    }

    [TestMethod]
    public void AddTask_NotifiesObserverWithCreatedEvent()
    {
        _manager.AddTask(TestHelper.MakeTask(3, "Observed", 5));

        Assert.AreEqual(1, _observer.Events.Count);
        Assert.AreEqual("TaskCreated:3", _observer.Events[0]);
    }

    [TestMethod]
    public void ChangeStatus_ExistingTask_UpdatesStatusAndNotifiesObserver()
    {
        _manager.AddTask(TestHelper.MakeTask(1, "Task", 5));

        _manager.ChangeStatus(1, WorkStatus.Done);

        Assert.AreEqual(WorkStatus.Done, _manager.GetById(1).Status);
        Assert.AreEqual("StatusChanged:1", _observer.Events[1]);
    }

    [TestMethod]
    public void ChangeStatus_UnknownTask_ThrowsEntityNotFoundException()
    {
        Assert.Throws<EntityNotFoundException>(() => _manager.ChangeStatus(99, WorkStatus.Done));
    }

    [TestMethod]
    public void UpdateTask_ValidValues_ChangesTask()
    {
        _manager.AddTask(TestHelper.MakeTask(1, "Old title", 5));

        _manager.UpdateTask(1, "New title", "New description", DateTime.Today.AddDays(9), Priority.High, "Carol");

        TaskItem task = _manager.GetById(1);
        Assert.AreEqual("New title", task.Title);
        Assert.AreEqual(Priority.High, task.Priority);
        Assert.AreEqual("Carol", task.Assignee);
    }

    [TestMethod]
    public void UpdateTask_InvalidTitle_LeavesTaskUnchanged()
    {
        _manager.AddTask(TestHelper.MakeTask(1, "Original", 5, Priority.Low));

        Assert.Throws<InvalidTaskDataException>(() =>
            _manager.UpdateTask(1, "", "", DateTime.Today.AddDays(9), Priority.High, "Carol"));

        TaskItem task = _manager.GetById(1);
        Assert.AreEqual("Original", task.Title);
        Assert.AreEqual(Priority.Low, task.Priority);
    }

    [TestMethod]
    public void DeleteTask_ExistingTask_RemovesIt()
    {
        _manager.AddTask(TestHelper.MakeTask(1, "To delete", 5));

        _manager.DeleteTask(1);

        Assert.IsNull(_manager.FindById(1));
        Assert.AreEqual(0, _manager.Count);
    }

    [TestMethod]
    public void GetOverdue_ReturnsOnlyOverdueTasksOldestFirst()
    {
        _manager.AddTask(TestHelper.MakeTask(1, "Very late", -5));
        _manager.AddTask(TestHelper.MakeTask(2, "Future", 5));
        _manager.AddTask(TestHelper.MakeTask(3, "Late", -1));
        _manager.AddTask(TestHelper.MakeTask(4, "Late but done", -3, status: WorkStatus.Done));

        List<TaskItem> overdue = _manager.GetOverdue(DateTime.Today);

        Assert.AreEqual(2, overdue.Count);
        Assert.AreEqual(1, overdue[0].Id);
        Assert.AreEqual(3, overdue[1].Id);
    }

    [TestMethod]
    public void GetUpcoming_ReturnsOnlyTasksInsideWindow()
    {
        _manager.AddTask(TestHelper.MakeTask(1, "Tomorrow", 1));
        _manager.AddTask(TestHelper.MakeTask(2, "Next month", 30));
        _manager.AddTask(TestHelper.MakeTask(3, "Overdue", -2));

        List<TaskItem> upcoming = _manager.GetUpcoming(DateTime.Today, 7);

        Assert.AreEqual(1, upcoming.Count);
        Assert.AreEqual(1, upcoming[0].Id);
    }

    [TestMethod]
    public void GetStatusCounts_CountsEachStatus()
    {
        _manager.AddTask(TestHelper.MakeTask(1, "A", 1));
        _manager.AddTask(TestHelper.MakeTask(2, "B", 1, status: WorkStatus.Done));
        _manager.AddTask(TestHelper.MakeTask(3, "C", 1, status: WorkStatus.Done));

        Dictionary<WorkStatus, int> counts = _manager.GetStatusCounts();

        Assert.AreEqual(1, counts[WorkStatus.ToDo]);
        Assert.AreEqual(0, counts[WorkStatus.InProgress]);
        Assert.AreEqual(2, counts[WorkStatus.Done]);
    }

    [TestMethod]
    public void Load_SkipsDuplicateIdsFromStore()
    {
        _store.Items = new List<TaskItem>
        {
            TestHelper.MakeTask(1, "First", 1),
            TestHelper.MakeTask(1, "Duplicate", 2),
            TestHelper.MakeTask(2, "Second", 3)
        };

        _manager.Load();

        Assert.AreEqual(2, _manager.Count);
        Assert.AreEqual("First", _manager.GetById(1).Title);
    }
}
