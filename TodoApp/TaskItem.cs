namespace TodoApp;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool IsDone { get; set; }

    public override string ToString()
    {
        string status = IsDone ? "[x]" : "[ ]";
        return $"{Id}. {status} {Title}";
    }
}