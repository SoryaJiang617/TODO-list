using System.Threading;
using Backend.Application.Todos;
using Backend.Infrastructure;
using Xunit;

public class TodoHandlersTests
{
    [Fact]
    public async Task Create_Should_Create_Item()
    {
        var repo = new InMemoryTodoRepository();
        var handler = new CreateTodoHandler(repo);

        var created = await handler.Handle(new CreateTodoRequest("Task A"), CancellationToken.None);

        Assert.NotNull(created);
        Assert.False(created.IsDone);
        Assert.Equal("Task A", created.Title);
    }

    [Fact]
    public async Task Create_Should_Throw_On_Empty_Title()
    {
        var repo = new InMemoryTodoRepository();
        var handler = new CreateTodoHandler(repo);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            handler.Handle(new CreateTodoRequest("   "), CancellationToken.None));
    }

    [Fact]
    public async Task Delete_Should_Return_False_When_Id_Not_Found()
    {
        var repo = new InMemoryTodoRepository();
        var handler = new DeleteTodoHandler(repo);

        var ok = await handler.Handle(new DeleteTodoRequest(Guid.NewGuid()), CancellationToken.None);

        Assert.False(ok);
    }
}
