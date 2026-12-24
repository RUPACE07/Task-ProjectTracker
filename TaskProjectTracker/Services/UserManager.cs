using TaskProjectTracker.Exceptions;
using TaskProjectTracker.Interfaces;
using TaskProjectTracker.Models;
using TaskProjectTracker.Patterns;

namespace TaskProjectTracker.Services;

/// <summary>Manages the List&lt;User&gt; (team members).</summary>
public class UserManager
{
    private readonly List<User> _users = new List<User>();
    private readonly IDataStore<User> _store;
    private readonly Logger _logger = Logger.GetInstance();

    public bool AutoSave { get; set; } = true;

    public string? LoadWarning => _store.LastLoadWarning;

    public UserManager(IDataStore<User> store)
    {
        _store = store;
    }

    public void Load()
    {
        _users.Clear();
        foreach (User user in _store.Load())
        {
            if (user.Id > 0 && !string.IsNullOrWhiteSpace(user.Name) && FindById(user.Id) == null)
            {
                _users.Add(user);
            }
            else
            {
                _logger.LogWarning("Skipped an invalid or duplicate team member record while loading.");
            }
        }
    }

    public void Save()
    {
        _store.Save(_users);
    }

    public List<User> GetAll()
    {
        return new List<User>(_users);
    }

    public int GetNextId()
    {
        int highest = 0;
        foreach (User user in _users)
        {
            if (user.Id > highest)
            {
                highest = user.Id;
            }
        }
        return highest + 1;
    }

    public User? FindById(int id)
    {
        foreach (User user in _users)
        {
            if (user.Id == id)
            {
                return user;
            }
        }
        return null;
    }

    public User? FindByName(string name)
    {
        foreach (User user in _users)
        {
            if (user.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return user;
            }
        }
        return null;
    }

    public User AddUser(User user)
    {
        if (FindById(user.Id) != null)
        {
            throw new DuplicateIdException("team member", user.Id);
        }
        if (FindByName(user.Name) != null)
        {
            throw new InvalidTaskDataException($"A team member named \"{user.Name}\" already exists.");
        }
        _users.Add(user);
        _logger.Log($"Team member added: #{user.Id} \"{user.Name}\".");
        if (AutoSave)
        {
            Save();
        }
        return user;
    }

    /// <summary>Method overloading: creates a team member with the next free ID.</summary>
    public User AddUser(string name, string email)
    {
        return AddUser(new User(GetNextId(), name, email));
    }
}
