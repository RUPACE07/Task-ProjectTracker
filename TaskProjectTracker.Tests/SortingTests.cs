using TaskProjectTracker.Models;
using TaskProjectTracker.Patterns;
using TaskProjectTracker.Services;

namespace TaskProjectTracker.Tests;

[TestClass]
public sealed class SortingTests
{
    private string _folder = "";

    [TestInitialize]
    public void Setup()
    {
        _folder = TestHelper.CreateTempFolder();
    }

    [TestCleanup]
    public void Cleanup()
    {
        TestHelper.DeleteFolder(_folder);
    }

    private static List<TaskItem> MixedTasks()
    {
        return new List<TaskItem>
        {
            TestHelper.MakeTask(1, "Medium, later", 9, Priority.Medium),
            TestHelper.MakeTask(2, "Low", 2, Priority.Low),
            TestHelper.MakeTask(3, "High, later", 8, Priority.High),
            TestHelper.MakeTask(4, "High, sooner", 3, Priority.High),
            TestHelper.MakeTask(5, "Medium, sooner", 1, Priority.Medium)
        };
    }

    private static List<int> Ids(List<TaskItem> tasks)
    {
        return tasks.ConvertAll(t => t.Id);
    }

    [TestMethod]
    public void BubbleSortByPriority_OrdersHighFirstThenEarlierDueDate()
    {
        List<TaskItem> tasks = MixedTasks();

        SortService.BubbleSortByPriority(tasks);

        CollectionAssert.AreEqual(new List<int> { 4, 3, 5, 1, 2 }, Ids(tasks));
    }

    [TestMethod]
    public void InsertionSortByDueDate_OrdersEarliestFirst()
    {
        List<TaskItem> tasks = MixedTasks();

        SortService.InsertionSortByDueDate(tasks);

        CollectionAssert.AreEqual(new List<int> { 5, 2, 4, 3, 1 }, Ids(tasks));
    }

    [TestMethod]
    public void InsertionSortByDueDate_SameDate_HigherPriorityFirst()
    {
        List<TaskItem> tasks = new List<TaskItem>
        {
            TestHelper.MakeTask(1, "Low", 4, Priority.Low),
            TestHelper.MakeTask(2, "High", 4, Priority.High)
        };

        SortService.InsertionSortByDueDate(tasks);

        Assert.AreEqual(2, tasks[0].Id);
    }

    [TestMethod]
    public void InsertionSortById_OrdersAscending()
    {
        List<TaskItem> tasks = MixedTasks();
        tasks.Reverse();

        SortService.InsertionSortById(tasks);

        CollectionAssert.AreEqual(new List<int> { 1, 2, 3, 4, 5 }, Ids(tasks));
    }

    [TestMethod]
    public void ManualSorts_GiveSameOrderAsBuiltInSorts()
    {
        List<TaskItem> manualPriority = MixedTasks();
        List<TaskItem> builtInPriority = MixedTasks();
        List<TaskItem> manualDate = MixedTasks();
        List<TaskItem> builtInDate = MixedTasks();

        SortService.BubbleSortByPriority(manualPriority);
        SortService.BuiltInSortByPriority(builtInPriority);
        SortService.InsertionSortByDueDate(manualDate);
        SortService.BuiltInSortByDueDate(builtInDate);

        CollectionAssert.AreEqual(Ids(builtInPriority), Ids(manualPriority));
        CollectionAssert.AreEqual(Ids(builtInDate), Ids(manualDate));
    }

    [TestMethod]
    public void Sort_EmptyAndSingleItemLists_DoNotFail()
    {
        List<TaskItem> empty = new List<TaskItem>();
        List<TaskItem> single = new List<TaskItem> { TestHelper.MakeTask(1, "Only", 1) };

        SortService.BubbleSortByPriority(empty);
        SortService.InsertionSortByDueDate(empty);
        SortService.BubbleSortByPriority(single);
        SortService.InsertionSortByDueDate(single);

        Assert.AreEqual(0, empty.Count);
        Assert.AreEqual(1, single.Count);
    }

    [TestMethod]
    public void TaskManager_GetSortedByPriority_DoesNotChangeStoredOrder()
    {
        TaskManager manager = new TaskManager(new InMemoryStore<TaskItem>(), new TaskEventPublisher());
        foreach (TaskItem task in MixedTasks())
        {
            manager.AddTask(task);
        }

        List<TaskItem> sorted = manager.GetSortedByPriority();

        Assert.AreEqual(4, sorted[0].Id);                           // sorted copy starts with the top task
        CollectionAssert.AreEqual(new List<int> { 1, 2, 3, 4, 5 }, Ids(manager.GetAll())); // original order kept
    }
}
