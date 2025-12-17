
namespace TaskManager.Models;
public class Attachment
{
    public int Id { get; }
    public int TaskId { get; }
    public int UserId { get; }
    public string FileName { get; }
    public string FileUrl { get; }
    public DateTime UploadedAt { get; } = DateTime.UtcNow;
    public Attachment(int id, int taskId, int userId, string fileName, string fileUrl)
    {
        Id = id; TaskId = taskId; UserId = userId; FileName = fileName; FileUrl = fileUrl;
    }
}
