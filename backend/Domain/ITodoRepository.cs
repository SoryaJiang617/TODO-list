namespace Backend.Domain;

public interface ITodoRepository
{
    Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken ct);
    Task<TodoItem> CreateAsync(string title, CancellationToken ct);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct);
}
