
namespace TaskManager.Models;
public class User
{
    public int Id { get; }
    public string Name { get; private set; }
    public string Email { get; private set; }
    private string PasswordHash { get; }
    public DateTime CreatedAt { get; } = DateTime.UtcNow;

    public User(int id, string name, string email, string passwordHash)
    {
        Id = id; Name = name; Email = email; PasswordHash = passwordHash;
    }
}
