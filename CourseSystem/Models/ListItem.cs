namespace CourseSystem.Models;

public class ListItem
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public DateTime DeadLine { get; set; }
    public string? FileName { get; set; }
}
