
namespace TaskManager.Models;
public class Tasks
{
    public int Id { get; }
    public int TaskListId { get; }
    public int CreatedBy { get; }
    public int AssignedTo { get; }
    public string Title { get; private set; }
    public string Description { get; private set; } = "";
    public string Status { get; private set; } = "Open";
    public int Priority { get; private set; }
    public DateTime? DueDate { get; private set; }
    public DateTime CreatedAt { get; } = DateTime.UtcNow;
    public Tasks(int id, int taskListId, int createdBy, int assignedTo, string title, string description = "", string status = "Open", int priority = 0, DateTime? dueDate = null)
    {
        Id = id;
        TaskListId = taskListId;
        CreatedBy = createdBy;
        AssignedTo = assignedTo;
        Title = title;
        Description = description ?? string.Empty;
        Status = string.IsNullOrWhiteSpace(status) ? "Open" : status;
        Priority = priority;
        DueDate = dueDate;
    }
}
