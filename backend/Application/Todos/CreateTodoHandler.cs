using MediatR;
using Backend.Domain;

namespace Backend.Application.Todos;

public sealed class CreateTodoHandler : IRequestHandler<CreateTodoRequest, TodoItem>
{
    private readonly ITodoRepository _repo;
    public CreateTodoHandler(ITodoRepository repo) => _repo = repo;

    public async Task<TodoItem> Handle(CreateTodoRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("Title is required.");
        return await _repo.CreateAsync(request.Title, ct);
    }
}
