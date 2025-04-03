using todoApp.API.Middlewares;
using todoApp.Library.Application.Interfaces;
using TaskFactory = todoApp.Library.Application.Factories.TaskFactory;
using TaskBuilder = todoApp.Library.Application.Builders.TaskBuilder;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

/// Custom middleware
builder.Services.AddSingleton<ErrorHandlingMiddleware>();

/// Factories
builder.Services.AddSingleton<ITaskFactory, TaskFactory>();

/// Builders
builder.Services.AddSingleton<ITaskBuilder, TaskBuilder>();

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
