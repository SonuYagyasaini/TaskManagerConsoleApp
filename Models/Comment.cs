
namespace TaskManager.Models;
public class Comment
{
    public int Id { get; }
    public int TaskId { get; }
    public int UserId { get; }
    public string Content { get; }
    public DateTime CreatedAt { get; } = DateTime.UtcNow;
    public Comment(int id, int taskId, int userId, string content)
    {
        Id = id; TaskId = taskId; UserId = userId; Content = content;
    }
}
