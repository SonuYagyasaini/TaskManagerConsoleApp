
using TaskManager.Models;
namespace TaskManager.Data;

public static class FakeDatabase
{
    public static List<User> Users = new();
    public static List<Project> Projects = new();
    public static List<TaskList> TaskLists = new();
    public static List<Tasks> Tasks = new();
    public static List<SubTask> SubTasks = new();
    public static List<Comment> Comments = new();
    public static List<Attachment> Attachments = new();
    public static List<Reminder> Reminders = new();
    public static List<Tag> Tags = new();
    public static List<TaskTag> TaskTags = new();
}
