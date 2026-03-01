using MediatR;
using Backend.Domain;

namespace Backend.Application.Todos;

// Query
public sealed record GetTodosRequest() : IRequest<IReadOnlyList<TodoItem>>;

public sealed class GetTodosHandler : IRequestHandler<GetTodosRequest, IReadOnlyList<TodoItem>>
{
    private readonly ITodoRepository _repo;
    public GetTodosHandler(ITodoRepository repo) => _repo = repo;

    public Task<IReadOnlyList<TodoItem>> Handle(GetTodosRequest request, CancellationToken ct)
        => _repo.GetAllAsync(ct);
}
