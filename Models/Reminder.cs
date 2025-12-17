
namespace TaskManager.Models;
public class Reminder
{
    public int Id { get; }
    public int TaskId { get; }
    public int UserId { get; }
    public DateTime RemindAt { get; }
    public Reminder(int id, int taskId, int userId, DateTime remindAt)
    {
        Id = id; TaskId = taskId; UserId = userId; RemindAt = remindAt;
    }
}
