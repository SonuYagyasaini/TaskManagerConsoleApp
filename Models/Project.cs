
namespace TaskManager.Models;
public class Project
{
    public int Id { get; }
    public int OwnerId { get; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public DateTime CreatedAt { get; } = DateTime.UtcNow;

    public Project(int id, int ownerId, string name, string description)
    {
        Id = id; OwnerId = ownerId; Name = name; Description = description;
    }
}
