
namespace TaskManager.Models;
public class TaskTag
{
    public int Id { get; }
    public int TaskId { get; }
    public int TagId { get; }
    public TaskTag(int id, int taskId, int tagId)
    {
        Id = id; TaskId = taskId; TagId = tagId;
    }
}
