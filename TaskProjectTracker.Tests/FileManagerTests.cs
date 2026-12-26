using TaskProjectTracker.Exceptions;
using TaskProjectTracker.Models;
using TaskProjectTracker.Services;

namespace TaskProjectTracker.Tests;

[TestClass]
public sealed class FileManagerTests
{
    private string _folder = "";
    private string _file = "";

    [TestInitialize]
    public void Setup()
    {
        _folder = TestHelper.CreateTempFolder();
        _file = Path.Combine(_folder, "tasks.json");
    }

    [TestCleanup]
    public void Cleanup()
    {
        TestHelper.DeleteFolder(_folder);
    }

    [TestMethod]
    public void SaveThenLoad_RoundTrip_PreservesAllFields()
    {
        FileManager<TaskItem> files = new FileManager<TaskItem>(_file);
        TaskItem original = new TaskItem(7, "Round trip", "Check JSON", new DateTime(2027, 3, 15), Priority.High, "Bob");
        original.Status = WorkStatus.InProgress;
        original.ProjectId = 2;

        files.Save(new List<TaskItem> { original });
        List<TaskItem> loaded = new FileManager<TaskItem>(_file).Load();

        Assert.AreEqual(1, loaded.Count);
        Assert.AreEqual(7, loaded[0].Id);
        Assert.AreEqual("Round trip", loaded[0].Title);
        Assert.AreEqual("Check JSON", loaded[0].Description);
        Assert.AreEqual(new DateTime(2027, 3, 15), loaded[0].DueDate);
        Assert.AreEqual(Priority.High, loaded[0].Priority);
        Assert.AreEqual(WorkStatus.InProgress, loaded[0].Status);
        Assert.AreEqual("Bob", loaded[0].Assignee);
        Assert.AreEqual(2, loaded[0].ProjectId);
    }

    [TestMethod]
    public void Load_MissingFile_ReturnsEmptyListWithoutWarning()
    {
        FileManager<TaskItem> files = new FileManager<TaskItem>(_file);

        List<TaskItem> loaded = files.Load();

        Assert.AreEqual(0, loaded.Count);
        Assert.IsNull(files.LastLoadWarning);
    }

    [TestMethod]
    public void Load_EmptyFile_ReturnsEmptyList()
    {
        File.WriteAllText(_file, "   ");
        FileManager<TaskItem> files = new FileManager<TaskItem>(_file);

        List<TaskItem> loaded = files.Load();

        Assert.AreEqual(0, loaded.Count);
        Assert.IsNull(files.LastLoadWarning);
    }

    [TestMethod]
    public void Load_MalformedJson_ReturnsEmptyListKeepsBackupAndSetsWarning()
    {
        string badJson = "[ { \"Id\": 1, \"Name\": \"broken\", ";
        File.WriteAllText(_file, badJson);
        FileManager<TaskItem> files = new FileManager<TaskItem>(_file);

        List<TaskItem> loaded = files.Load();

        Assert.AreEqual(0, loaded.Count);
        Assert.IsNotNull(files.LastLoadWarning);
        string[] backups = Directory.GetFiles(_folder, "tasks.json.corrupt-*.bak");
        Assert.AreEqual(1, backups.Length);
        Assert.AreEqual(badJson, File.ReadAllText(backups[0]));   // the original content was not lost
    }

    [TestMethod]
    public void Load_RecordBreakingValidationRules_IsTreatedAsMalformed()
    {
        File.WriteAllText(_file, "[{\"Id\":0,\"Name\":\"bad id\"}]");
        FileManager<TaskItem> files = new FileManager<TaskItem>(_file);

        List<TaskItem> loaded = files.Load();

        Assert.AreEqual(0, loaded.Count);
        Assert.IsNotNull(files.LastLoadWarning);
    }

    [TestMethod]
    public void Save_ExistingFile_KeepsPreviousVersionAsBackup()
    {
        FileManager<TaskItem> files = new FileManager<TaskItem>(_file);
        files.Save(new List<TaskItem> { TestHelper.MakeTask(1, "Version one", 1) });
        files.Save(new List<TaskItem> { TestHelper.MakeTask(1, "Version one", 1), TestHelper.MakeTask(2, "Version two", 2) });

        List<TaskItem> current = new FileManager<TaskItem>(_file).Load();
        List<TaskItem> backup = new FileManager<TaskItem>(_file + ".bak").Load();

        Assert.AreEqual(2, current.Count);
        Assert.AreEqual(1, backup.Count);
    }

    [TestMethod]
    public void Save_PathInsideAFile_ThrowsDataFileException()
    {
        string blocker = Path.Combine(_folder, "blocker");
        File.WriteAllText(blocker, "I am a file, not a folder");
        FileManager<TaskItem> files = new FileManager<TaskItem>(Path.Combine(blocker, "tasks.json"));

        Assert.Throws<DataFileException>(() => files.Save(new List<TaskItem>()));
    }

    [TestMethod]
    public void FileManager_WorksForOtherTypesToo_GenericClass()
    {
        FileManager<Project> files = new FileManager<Project>(Path.Combine(_folder, "projects.json"));
        files.Save(new List<Project> { new Project(1, "Website", "New site", new DateTime(2027, 1, 31)) });

        List<Project> loaded = files.Load();

        Assert.AreEqual(1, loaded.Count);
        Assert.AreEqual("Website", loaded[0].Name);
    }
}
