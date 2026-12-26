using TaskProjectTracker.Models;
using TaskProjectTracker.Patterns;
using TaskProjectTracker.Services;

namespace TaskProjectTracker.Tests;

[TestClass]
public sealed class SearchTests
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

    private static List<TaskItem> SampleTasks()
    {
        return new List<TaskItem>
        {
            TestHelper.MakeTask(3, "Write API documentation", 3, assignee: "Carol"),
            TestHelper.MakeTask(1, "Design login page", 1, assignee: "Alice"),
            TestHelper.MakeTask(2, "Fix payment bug", 2, assignee: "Alice"),
            TestHelper.MakeTask(5, "Create user manual", 5, assignee: "Dave"),
            TestHelper.MakeTask(4, "Review documentation", 4, assignee: "Bob")
        };
    }

    [TestMethod]
    public void LinearSearchById_ExistingId_ReturnsTask()
    {
        TaskItem? found = SearchService.LinearSearchById(SampleTasks(), 2);

        Assert.IsNotNull(found);
        Assert.AreEqual("Fix payment bug", found.Title);
    }

    [TestMethod]
    public void LinearSearchById_NonexistentId_ReturnsNull()
    {
        TaskItem? found = SearchService.LinearSearchById(SampleTasks(), 99);

        Assert.IsNull(found);
    }

    [TestMethod]
    public void LinearSearchByTitle_PartialTextIgnoringCase_ReturnsAllMatches()
    {
        List<TaskItem> matches = SearchService.LinearSearchByTitle(SampleTasks(), "DOCUMENTATION");

        Assert.AreEqual(2, matches.Count);
    }

    [TestMethod]
    public void LinearSearchByTitle_NoMatch_ReturnsEmptyList()
    {
        List<TaskItem> matches = SearchService.LinearSearchByTitle(SampleTasks(), "zzz");

        Assert.AreEqual(0, matches.Count);
    }

    [TestMethod]
    public void LinearSearchByAssignee_ReturnsOnlyThatPersonsTasks()
    {
        List<TaskItem> matches = SearchService.LinearSearchByAssignee(SampleTasks(), "alice");

        Assert.AreEqual(2, matches.Count);
        Assert.IsTrue(matches.TrueForAll(t => t.Assignee == "Alice"));
    }

    [TestMethod]
    public void BinarySearchById_SortedList_FindsExistingId()
    {
        List<TaskItem> sorted = SampleTasks();
        SortService.InsertionSortById(sorted);

        TaskItem? found = SearchService.BinarySearchById(sorted, 4);

        Assert.IsNotNull(found);
        Assert.AreEqual("Review documentation", found.Title);
    }

    [TestMethod]
    public void BinarySearchById_SortedList_ReturnsNullForMissingId()
    {
        List<TaskItem> sorted = SampleTasks();
        SortService.InsertionSortById(sorted);

        Assert.IsNull(SearchService.BinarySearchById(sorted, 42));
    }

    [TestMethod]
    public void BinarySearchById_EmptyList_ReturnsNull()
    {
        Assert.IsNull(SearchService.BinarySearchById(new List<TaskItem>(), 1));
    }

    [TestMethod]
    public void TaskManager_SearchOverloads_ReturnMatchingResults()
    {
        TaskManager manager = new TaskManager(new InMemoryStore<TaskItem>(), new TaskEventPublisher());
        foreach (TaskItem task in SampleTasks())
        {
            manager.AddTask(task);
        }

        Assert.AreEqual(1, manager.Search(3).Count);            // Search(int id)
        Assert.AreEqual(0, manager.Search(77).Count);
        Assert.AreEqual(2, manager.Search("documentation").Count); // Search(string keyword)
        Assert.AreEqual(5, manager.Search(WorkStatus.ToDo).Count); // Search(WorkStatus status)
        Assert.IsNotNull(manager.BinarySearchById(5));          // sorts a copy, then binary search
    }
}
