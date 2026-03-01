using System.Collections.Concurrent;
using Backend.Domain;

namespace Backend.Infrastructure;

public class InMemoryTodoRepository : ITodoRepository
{
    private readonly ConcurrentDictionary<Guid, TodoItem> _store = new();

    public InMemoryTodoRepository()
    {
        // data
        var a = new TodoItem { Id = Guid.NewGuid(), Title = "Read the spec", IsDone = false };
        var b = new TodoItem { Id = Guid.NewGuid(), Title = "Build Angular UI", IsDone = false };
        var c = new TodoItem { Id = Guid.NewGuid(), Title = "Wire up .NET API", IsDone = true  };
        _store[a.Id] = a; _store[b.Id] = b; _store[c.Id] = c;
    }
    public Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken ct)
        => Task.FromResult((IReadOnlyList<TodoItem>)_store.Values.OrderBy(x => x.Title).ToList());

    public Task<TodoItem> CreateAsync(string title, CancellationToken ct)
    {
        var item = new TodoItem { Id = Guid.NewGuid(), Title = title.Trim(), IsDone = false };
        _store[item.Id] = item;
        return Task.FromResult(item);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken ct)
        => Task.FromResult(_store.TryRemove(id, out _));
}
