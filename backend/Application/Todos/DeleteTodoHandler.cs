using MediatR;
using Backend.Domain;

namespace Backend.Application.Todos;

// Command
public sealed record DeleteTodoRequest(Guid Id) : IRequest<bool>;

public sealed class DeleteTodoHandler : IRequestHandler<DeleteTodoRequest, bool>
{
    private readonly ITodoRepository _repo;
    public DeleteTodoHandler(ITodoRepository repo) => _repo = repo;

    public Task<bool> Handle(DeleteTodoRequest request, CancellationToken ct)
        => _repo.DeleteAsync(request.Id, ct);
}
