using TaskProjectTracker.Exceptions;

namespace TaskProjectTracker.Models;

/// <summary>A team member who can be assigned tasks.</summary>
public class User : TrackerEntity
{
    private string _email = "";

    public string Email
    {
        get => _email;
        set
        {
            string cleaned = value?.Trim() ?? "";
            if (cleaned.Length > 0 && !cleaned.Contains('@'))
            {
                throw new InvalidTaskDataException("E-mail address must contain '@'.");
            }
            _email = cleaned;
        }
    }

    public User()
    {
    }

    public User(int id, string name, string email) : base(id, name)
    {
        Email = email;
    }

    public override string Describe()
    {
        string mail = _email.Length > 0 ? _email : "no e-mail";
        return $"Team member #{Id} {Name} ({mail})";
    }
}
