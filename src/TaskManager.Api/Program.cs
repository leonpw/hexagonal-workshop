using TaskManager.Application;
using TaskManager.Application.Ports;
using TaskManager.Infrastructure;
using TaskManager.Api;

var builder = WebApplication.CreateBuilder(args);

// Composition root: the ONLY place that knows concrete classes.
// Adapters in -> application -> adapters out.
builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();
builder.Services.AddSingleton<ITaskManager, TaskManagerService>();

builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();
app.MapTaskEndpoints();

app.Run();
