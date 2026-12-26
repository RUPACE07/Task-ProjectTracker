using TaskProjectTracker.Exceptions;
using TaskProjectTracker.Models;

namespace TaskProjectTracker.Tests;

[TestClass]
public sealed class TaskTests
{
    [TestMethod]
    public void Constructor_ValidData_SetsAllProperties()
    {
        // Arrange + Act
        DateTime due = DateTime.Today.AddDays(5);
        TaskItem task = new TaskItem(1, "Write report", "Chapter 1", due, Priority.High, "Alice");

        // Assert
        Assert.AreEqual(1, task.Id);
        Assert.AreEqual("Write report", task.Title);
        Assert.AreEqual("Chapter 1", task.Description);
        Assert.AreEqual(due, task.DueDate);
        Assert.AreEqual(Priority.High, task.Priority);
        Assert.AreEqual("Alice", task.Assignee);
        Assert.AreEqual(WorkStatus.ToDo, task.Status);
    }

    [TestMethod]
    public void Constructor_EmptyTitle_ThrowsInvalidTaskDataException()
    {
        Assert.Throws<InvalidTaskDataException>(() => new TaskItem(1, "   ", DateTime.Today));
    }

    [TestMethod]
    public void Constructor_NonPositiveId_ThrowsInvalidTaskDataException()
    {
        Assert.Throws<InvalidTaskDataException>(() => new TaskItem(0, "Valid title", DateTime.Today));
    }

    [TestMethod]
    public void Constructor_BlankAssignee_BecomesUnassigned()
    {
        TaskItem task = new TaskItem(1, "Task", "", DateTime.Today, Priority.Low, "  ");

        Assert.AreEqual("Unassigned", task.Assignee);
    }

    [TestMethod]
    public void ChangeStatus_NewStatus_UpdatesStatus()
    {
        TaskItem task = TestHelper.MakeTask(1, "Task", 3);

        task.ChangeStatus(WorkStatus.InProgress);

        Assert.AreEqual(WorkStatus.InProgress, task.Status);
    }

    [TestMethod]
    public void ChangeStatus_SameStatus_ThrowsInvalidTaskDataException()
    {
        TaskItem task = TestHelper.MakeTask(1, "Task", 3, status: WorkStatus.InProgress);

        Assert.Throws<InvalidTaskDataException>(() => task.ChangeStatus(WorkStatus.InProgress));
    }

    [TestMethod]
    public void ChangeStatus_UndefinedValue_ThrowsInvalidTaskDataException()
    {
        TaskItem task = TestHelper.MakeTask(1, "Task", 3);

        Assert.Throws<InvalidTaskDataException>(() => task.ChangeStatus((WorkStatus)99));
    }

    [TestMethod]
    public void IsOverdue_PastDueAndNotDone_ReturnsTrue()
    {
        TaskItem task = TestHelper.MakeTask(1, "Late task", -2);

        Assert.IsTrue(task.IsOverdue(DateTime.Today));
    }

    [TestMethod]
    public void IsOverdue_PastDueButDone_ReturnsFalse()
    {
        TaskItem task = TestHelper.MakeTask(1, "Finished late", -2, status: WorkStatus.Done);

        Assert.IsFalse(task.IsOverdue(DateTime.Today));
    }

    [TestMethod]
    public void IsOverdue_DueToday_ReturnsFalse()
    {
        TaskItem task = TestHelper.MakeTask(1, "Due today", 0);

        Assert.IsFalse(task.IsOverdue(DateTime.Today));
    }

    [TestMethod]
    public void IsUpcoming_DueInThreeDaysWithinSevenDayWindow_ReturnsTrue()
    {
        TaskItem task = TestHelper.MakeTask(1, "Soon", 3);

        Assert.IsTrue(task.IsUpcoming(DateTime.Today, 7));
    }

    [TestMethod]
    public void IsUpcoming_DueInTenDaysOutsideSevenDayWindow_ReturnsFalse()
    {
        TaskItem task = TestHelper.MakeTask(1, "Later", 10);

        Assert.IsFalse(task.IsUpcoming(DateTime.Today, 7));
    }

    [TestMethod]
    public void Describe_ReturnsTextContainingTitleAndPriority()
    {
        // Polymorphism: Describe() is declared abstract in TrackerEntity and overridden here.
        TrackerEntity entity = TestHelper.MakeTask(7, "Polymorphic task", 1, Priority.High);

        string text = entity.Describe();

        Assert.IsTrue(text.Contains("Polymorphic task"));
        Assert.IsTrue(text.Contains("High"));
    }
}
