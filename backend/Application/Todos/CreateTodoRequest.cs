using MediatR;
using Backend.Domain;

namespace Backend.Application.Todos;

// Command
public sealed record CreateTodoRequest(string Title) : IRequest<TodoItem>;
