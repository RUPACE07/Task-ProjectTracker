using TaskProjectTracker.Models;
using TaskProjectTracker.Utilities;

namespace TaskProjectTracker.Tests;

[TestClass]
public sealed class InputValidatorTests
{
    [TestMethod]
    public void TryParseDate_ValidDate_ReturnsTrueAndDate()
    {
        bool ok = InputValidator.TryParseDate("2026-12-31", out DateTime date);

        Assert.IsTrue(ok);
        Assert.AreEqual(new DateTime(2026, 12, 31), date);
    }

    [TestMethod]
    public void TryParseDate_InvalidInputs_ReturnFalse()
    {
        Assert.IsFalse(InputValidator.TryParseDate("31/12/2026", out _));
        Assert.IsFalse(InputValidator.TryParseDate("2026-13-01", out _));
        Assert.IsFalse(InputValidator.TryParseDate("2026-02-30", out _));
        Assert.IsFalse(InputValidator.TryParseDate("", out _));
        Assert.IsFalse(InputValidator.TryParseDate(null, out _));
        Assert.IsFalse(InputValidator.TryParseDate("tomorrow", out _));
    }

    [TestMethod]
    public void TryParsePriority_NumbersAndNames_AreAccepted()
    {
        Assert.IsTrue(InputValidator.TryParsePriority("1", out Priority low));
        Assert.IsTrue(InputValidator.TryParsePriority(" HIGH ", out Priority high));
        Assert.IsTrue(InputValidator.TryParsePriority("medium", out Priority medium));

        Assert.AreEqual(Priority.Low, low);
        Assert.AreEqual(Priority.High, high);
        Assert.AreEqual(Priority.Medium, medium);
    }

    [TestMethod]
    public void TryParsePriority_InvalidValues_ReturnFalse()
    {
        Assert.IsFalse(InputValidator.TryParsePriority("0", out _));
        Assert.IsFalse(InputValidator.TryParsePriority("4", out _));
        Assert.IsFalse(InputValidator.TryParsePriority("urgent", out _));
        Assert.IsFalse(InputValidator.TryParsePriority("", out _));
    }

    [TestMethod]
    public void TryParseStatus_AcceptsNumbersAndSpacedNames()
    {
        Assert.IsTrue(InputValidator.TryParseStatus("in progress", out WorkStatus inProgress));
        Assert.IsTrue(InputValidator.TryParseStatus("3", out WorkStatus done));
        Assert.IsTrue(InputValidator.TryParseStatus("To Do", out WorkStatus toDo));

        Assert.AreEqual(WorkStatus.InProgress, inProgress);
        Assert.AreEqual(WorkStatus.Done, done);
        Assert.AreEqual(WorkStatus.ToDo, toDo);
    }

    [TestMethod]
    public void TryParseStatus_InvalidValue_ReturnsFalse()
    {
        Assert.IsFalse(InputValidator.TryParseStatus("finished", out _));
        Assert.IsFalse(InputValidator.TryParseStatus("7", out _));
    }
}
