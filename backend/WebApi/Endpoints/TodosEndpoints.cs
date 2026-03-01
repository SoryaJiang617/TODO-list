using MediatR;
using Microsoft.AspNetCore.Routing;
using Backend.Application.Todos;

namespace Backend.WebApi.Endpoints;

public static class TodosEndpoints
{
    public static IEndpointRouteBuilder MapTodos(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/todos", async (IMediator mediator, CancellationToken ct)
            => Results.Ok(await mediator.Send(new GetTodosRequest(), ct)));

        app.MapPost("/api/todos", async (CreateTodoRequest req, IMediator mediator, CancellationToken ct) =>
        {
            var created = await mediator.Send(req, ct);
            return Results.Created($"/api/todos/{created.Id}", created);
        });

        app.MapDelete("/api/todos/{id:guid}", async (Guid id, IMediator mediator, CancellationToken ct)
            => (await mediator.Send(new DeleteTodoRequest(id), ct)) ? Results.NoContent() : Results.NotFound());

        return app;
    }
}
