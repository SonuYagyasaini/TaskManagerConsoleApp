
using System;
using System.Linq;
using TaskManager.Data;
using TaskManager.Models;

Console.WriteLine("=== Task Manager Console App ===");

while (true)
{
    Console.WriteLine("\n1.Add User 2.Add Project 3.Add TaskList 4.Add Task");
    Console.WriteLine("5.Add SubTask 6.Add Comment 7.Add Attachment");
    Console.WriteLine("8.Add Reminder 9.Add Tag 10.Assign Tag to Task");
    Console.WriteLine("0.Exit");

    var choice = Console.ReadLine();
    switch (choice)
    {
        case "1": SafeExecute(AddUser); break;
        case "2": SafeExecute(AddProject); break;
        case "3": SafeExecute(AddTaskList); break;
        case "4": SafeExecute(AddTask); break;
        case "5": SafeExecute(AddSubTask); break;
        case "6": SafeExecute(AddComment); break;
        case "7": SafeExecute(AddAttachment); break;
        case "8": SafeExecute(AddReminder); break;
        case "9": SafeExecute(AddTag); break;
        case "10": SafeExecute(AssignTagToTask); break;
        case "0": return;
        default: Console.WriteLine("Unknown option"); break;
    }
}

static void SafeExecute(Action action)
{
    try
    {
        action();
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("Operation cancelled by user.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

// Helpers for input
static string ReadNonEmpty(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var s = Console.ReadLine();
        if (s is null) throw new OperationCanceledException();
        if (string.Equals(s.Trim(), "cancel", StringComparison.OrdinalIgnoreCase) || string.Equals(s.Trim(), "q", StringComparison.OrdinalIgnoreCase))
            throw new OperationCanceledException();
        if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
        Console.WriteLine("Value cannot be empty (or type 'cancel' to abort)");
    }
}

static int ReadInt(string prompt, Func<int,bool>? validator = null)
{
    while (true)
    {
        Console.Write(prompt);
        var s = Console.ReadLine();
        if (s is null) throw new OperationCanceledException();
        if (string.Equals(s.Trim(), "cancel", StringComparison.OrdinalIgnoreCase) || string.Equals(s.Trim(), "q", StringComparison.OrdinalIgnoreCase))
            throw new OperationCanceledException();
        if (int.TryParse(s, out var v) && (validator == null || validator(v))) return v;
        Console.WriteLine("Invalid number (or type 'cancel' to abort)");
    }
}

static DateTime? ReadOptionalDate(string prompt)
{
    Console.Write(prompt + " (leave empty to skip, or type 'cancel' to abort): ");
    var s = Console.ReadLine();
    if (s is null) throw new OperationCanceledException();
    if (string.Equals(s.Trim(), "cancel", StringComparison.OrdinalIgnoreCase) || string.Equals(s.Trim(), "q", StringComparison.OrdinalIgnoreCase))
        throw new OperationCanceledException();
    if (string.IsNullOrWhiteSpace(s)) return null;
    if (DateTime.TryParse(s, out var d)) return d;
    Console.WriteLine("Invalid date, skipping");
    return null;
}

// Display methods
static void DisplayUsers()
{
    Console.WriteLine("\n--- Users ---");
    foreach (var u in FakeDatabase.Users) Console.WriteLine($"{u.Id}: {u.Name} <{u.Email}>");
}

static void DisplayProjects()
{
    Console.WriteLine("\n--- Projects ---");
    foreach (var p in FakeDatabase.Projects) Console.WriteLine($"{p.Id}: {p.Name} (Owner:{p.OwnerId}) - {p.Description}");
}

static void DisplayTaskLists()
{
    Console.WriteLine("\n--- TaskLists ---");
    foreach (var t in FakeDatabase.TaskLists) Console.WriteLine($"{t.Id}: {t.Title} (Project:{t.ProjectId})");
}

static void DisplayTasks()
{
    Console.WriteLine("\n--- Tasks ---");
    foreach (var t in FakeDatabase.Tasks) Console.WriteLine($"{t.Id}: {t.Title} (List:{t.TaskListId}) AssignedTo:{t.AssignedTo} Status:{t.Status}");
}

static void DisplaySubTasks()
{
    Console.WriteLine("\n--- SubTasks ---");
    foreach (var s in FakeDatabase.SubTasks) Console.WriteLine($"{s.Id}: {s.Title} (Task:{s.TaskId}) Completed:{s.IsCompleted}");
}

static void DisplayComments()
{
    Console.WriteLine("\n--- Comments ---");
    foreach (var c in FakeDatabase.Comments) Console.WriteLine($"{c.Id}: (Task:{c.TaskId}) User:{c.UserId} - {c.Content}");
}

static void DisplayAttachments()
{
    Console.WriteLine("\n--- Attachments ---");
    foreach (var a in FakeDatabase.Attachments) Console.WriteLine($"{a.Id}: {a.FileName} (Task:{a.TaskId}) UploadedBy:{a.UserId}");
}

static void DisplayReminders()
{
    Console.WriteLine("\n--- Reminders ---");
    foreach (var r in FakeDatabase.Reminders) Console.WriteLine($"{r.Id}: (Task:{r.TaskId}) User:{r.UserId} At:{r.RemindAt}");
}

static void DisplayTags()
{
    Console.WriteLine("\n--- Tags ---");
    foreach (var t in FakeDatabase.Tags) Console.WriteLine($"{t.Id}: {t.Name} ({t.Color})");
}

static void DisplayTaskTags()
{
    Console.WriteLine("\n--- TaskTags ---");
    foreach (var tt in FakeDatabase.TaskTags) Console.WriteLine($"{tt.Id}: Task:{tt.TaskId} Tag:{tt.TagId}");
}

// Add methods
static void AddUser()
{
    var name = ReadNonEmpty("Name: ");
    string email;
    while (true)
    {
        email = ReadNonEmpty("Email: ");
        try
        {
            // validate email format
            var _ = new System.Net.Mail.MailAddress(email);
            break;
        }
        catch
        {
            Console.WriteLine("Invalid email format. Enter again or type 'cancel' to abort.");
        }
    }
    var password = ReadNonEmpty("Password (will be stored as hash placeholder): ");
    var id = FakeDatabase.Users.Count + 1;
    FakeDatabase.Users.Add(new User(id, name, email, password));
    Console.WriteLine("User added");
    DisplayUsers();
}

static void AddProject()
{
    if (!FakeDatabase.Users.Any()) { Console.WriteLine("No users exist. Please add a user first."); return; }
    DisplayUsers();
    var ownerId = ReadInt("Owner Id: ", i => FakeDatabase.Users.Any(u => u.Id == i));
    var name = ReadNonEmpty("Project Name: ");
    var desc = ReadNonEmpty("Description: ");
    var id = FakeDatabase.Projects.Count + 1;
    FakeDatabase.Projects.Add(new Project(id, ownerId, name, desc));
    Console.WriteLine("Project added");
    DisplayProjects();
}

static void AddTaskList()
{
    if (!FakeDatabase.Projects.Any()) { Console.WriteLine("No projects exist. Please add a project first."); return; }
    DisplayProjects();
    var projectId = ReadInt("Project Id: ", i => FakeDatabase.Projects.Any(p => p.Id == i));
    var title = ReadNonEmpty("Title: ");
    var sort = ReadInt("Sort Order: ");
    var id = FakeDatabase.TaskLists.Count + 1;
    FakeDatabase.TaskLists.Add(new TaskList(id, projectId, title, sort));
    Console.WriteLine("TaskList added");
    DisplayTaskLists();
}

static void AddTask()
{
    if (!FakeDatabase.TaskLists.Any()) { Console.WriteLine("No task lists. Add a task list first."); return; }
    if (!FakeDatabase.Users.Any()) { Console.WriteLine("No users. Add a user first."); return; }
    DisplayTaskLists();
    var taskListId = ReadInt("TaskList Id: ", i => FakeDatabase.TaskLists.Any(t => t.Id == i));
    DisplayUsers();
    var createdBy = ReadInt("Created By (User Id): ", i => FakeDatabase.Users.Any(u => u.Id == i));
    var assignedTo = ReadInt("Assigned To (User Id): ", i => FakeDatabase.Users.Any(u => u.Id == i));
    var title = ReadNonEmpty("Title: ");
    Console.Write("Description (optional): "); var desc = Console.ReadLine() ?? "";
    Console.Write("Status (default Open): "); var status = Console.ReadLine(); if (string.IsNullOrWhiteSpace(status)) status = "Open";
    var priority = ReadInt("Priority (integer): ");
    var due = ReadOptionalDate("Due Date (e.g. 2025-12-31)");
    var id = FakeDatabase.Tasks.Count + 1;
    FakeDatabase.Tasks.Add(new Tasks(id, taskListId, createdBy, assignedTo, title, desc, status, priority, due));
    Console.WriteLine("Task added");
    DisplayTasks();
}

static void AddSubTask()
{
    if (!FakeDatabase.Tasks.Any()) { Console.WriteLine("No tasks. Add a task first."); return; }
    DisplayTasks();
    var taskId = ReadInt("Task Id: ", i => FakeDatabase.Tasks.Any(t => t.Id == i));
    var title = ReadNonEmpty("Title: ");
    var id = FakeDatabase.SubTasks.Count + 1;
    FakeDatabase.SubTasks.Add(new SubTask(id, taskId, title));
    Console.WriteLine("SubTask added");
    DisplaySubTasks();
}

static void AddComment()
{
    if (!FakeDatabase.Tasks.Any()) { Console.WriteLine("No tasks."); return; }
    if (!FakeDatabase.Users.Any()) { Console.WriteLine("No users."); return; }
    DisplayTasks();
    var taskId = ReadInt("Task Id: ", i => FakeDatabase.Tasks.Any(t => t.Id == i));
    DisplayUsers();
    var userId = ReadInt("User Id: ", i => FakeDatabase.Users.Any(u => u.Id == i));
    var content = ReadNonEmpty("Content: ");
    var id = FakeDatabase.Comments.Count + 1;
    FakeDatabase.Comments.Add(new Comment(id, taskId, userId, content));
    Console.WriteLine("Comment added");
    DisplayComments();
}

static void AddAttachment()
{
    if (!FakeDatabase.Tasks.Any()) { Console.WriteLine("No tasks."); return; }
    if (!FakeDatabase.Users.Any()) { Console.WriteLine("No users."); return; }
    DisplayTasks();
    var taskId = ReadInt("Task Id: ", i => FakeDatabase.Tasks.Any(t => t.Id == i));
    DisplayUsers();
    var userId = ReadInt("User Id: ", i => FakeDatabase.Users.Any(u => u.Id == i));
    var file = ReadNonEmpty("File Name: ");
    var url = ReadNonEmpty("File Url: ");
    var id = FakeDatabase.Attachments.Count + 1;
    FakeDatabase.Attachments.Add(new Attachment(id, taskId, userId, file, url));
    Console.WriteLine("Attachment added");
    DisplayAttachments();
}

static void AddReminder()
{
    if (!FakeDatabase.Tasks.Any()) { Console.WriteLine("No tasks."); return; }
    if (!FakeDatabase.Users.Any()) { Console.WriteLine("No users."); return; }
    DisplayTasks();
    var taskId = ReadInt("Task Id: ", i => FakeDatabase.Tasks.Any(t => t.Id == i));
    DisplayUsers();
    var userId = ReadInt("User Id: ", i => FakeDatabase.Users.Any(u => u.Id == i));
    var remindAt = ReadOptionalDate("Remind At");
    if (remindAt == null) { Console.WriteLine("Reminder not added (no date)"); return; }
    var id = FakeDatabase.Reminders.Count + 1;
    FakeDatabase.Reminders.Add(new Reminder(id, taskId, userId, remindAt.Value));
    Console.WriteLine("Reminder added");
    DisplayReminders();
}

static void AddTag()
{
    var name = ReadNonEmpty("Tag Name: ");
    var color = ReadNonEmpty("Color: ");
    var id = FakeDatabase.Tags.Count + 1;
    FakeDatabase.Tags.Add(new Tag(id, name, color));
    Console.WriteLine("Tag added");
    DisplayTags();
}

static void AssignTagToTask()
{
    if (!FakeDatabase.Tasks.Any()) { Console.WriteLine("No tasks."); return; }
    if (!FakeDatabase.Tags.Any()) { Console.WriteLine("No tags."); return; }
    DisplayTasks();
    var taskId = ReadInt("Task Id: ", i => FakeDatabase.Tasks.Any(t => t.Id == i));
    DisplayTags();
    var tagId = ReadInt("Tag Id: ", i => FakeDatabase.Tags.Any(t => t.Id == i));
    var id = FakeDatabase.TaskTags.Count + 1;
    FakeDatabase.TaskTags.Add(new TaskTag(id, taskId, tagId));
    Console.WriteLine("Tag assigned to task");
    DisplayTaskTags();
}
