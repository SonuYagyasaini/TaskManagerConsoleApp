
namespace TaskManager.Models;
public class TaskList
{
    public int Id { get; }
    public int ProjectId { get; }
    public string Title { get; private set; }
    public int SortOrder { get; }

    public TaskList(int id, int projectId, string title, int sortOrder)
    {
        Id = id; ProjectId = projectId; Title = title; SortOrder = sortOrder;
    }
}
