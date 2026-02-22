using TodoMinimalApi.Models;
using TodoMinimalApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddEndpointsApiExplorer();  // still useful
builder.Services.AddSwaggerGen();            // ← this is from Swashbuckle

// Register your Mongo service
builder.Services.AddSingleton<TodoService>();

var app = builder.Build();

// Swagger UI in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Todo API v1");
        // Optional: open at root URL instead of /swagger
        // options.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

// Your endpoints (keep as-is)
app.MapGet("/todos", async (TodoService service) =>
    await service.GetAllAsync())
   .WithName("GetAllTodos");

app.MapGet("/todos/{id}", async (string id, TodoService service) =>
{
    var todo = await service.GetByIdAsync(id);
    return todo is null ? Results.NotFound() : Results.Ok(todo);
})
   .WithName("GetTodo");

app.MapPost("/todos", async (TodoItem todo, TodoService service) =>
{
    await service.CreateAsync(todo);
    return Results.Created($"/todos/{todo.Id}", todo);
})
   .WithName("CreateTodo");

app.MapPut("/todos/{id}", async (string id, TodoItem inputTodo, TodoService service) =>
{
    var existing = await service.GetByIdAsync(id);
    if (existing is null) return Results.NotFound();

    inputTodo.Id = id;
    await service.UpdateAsync(id, inputTodo);
    return Results.NoContent();
})
   .WithName("UpdateTodo");

app.MapDelete("/todos/{id}", async (string id, TodoService service) =>
{
    var todo = await service.GetByIdAsync(id);
    if (todo is null) return Results.NotFound();

    await service.RemoveAsync(id);
    return Results.NoContent();
})
   .WithName("DeleteTodo");

app.Run();