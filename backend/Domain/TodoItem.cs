namespace Backend.Domain;

public class TodoItem
{
    public Guid Id { get; init; }
    public string Title { get; init; } = default!;
    public bool IsDone { get; set; }
}
