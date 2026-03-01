using MediatR;
using System.Reflection;
using Backend.Domain;
using Backend.Infrastructure;
using Backend.WebApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// CORS
const string CorsPolicy = "_allowLocalAngular";
builder.Services.AddCors(o => o.AddPolicy(CorsPolicy, p =>
    p.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod()));

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// MediatR
builder.Services.AddMediatR(Assembly.GetExecutingAssembly());

builder.Services.AddSingleton<ITodoRepository, InMemoryTodoRepository>();

var app = builder.Build();

app.UseCors(CorsPolicy);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapTodos();

app.Run();
