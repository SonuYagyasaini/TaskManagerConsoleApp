
namespace TaskManager.Models;
public class Tag
{
    public int Id { get; }
    public string Name { get; }
    public string Color { get; }
    public Tag(int id, string name, string color)
    {
        Id = id; Name = name; Color = color;
    }
}
