
namespace TaskManager.Models;
public class SubTask
{
    public int Id { get; }
    public int TaskId { get; }
    public string Title { get; }
    public bool IsCompleted { get; private set; }
    public SubTask(int id, int taskId, string title)
    {
        Id = id; TaskId = taskId; Title = title;
    }
}
