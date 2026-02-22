using MongoDB.Driver;
using TodoMinimalApi.Models;

namespace TodoMinimalApi.Services;

public class TodoService
{
    private readonly IMongoCollection<TodoItem> _todosCollection;

    public TodoService(IConfiguration config)
    {
        var mongoSettings = config.GetSection("MongoDbSettings").Get<MongoDbSettings>();

        var client = new MongoClient(mongoSettings!.ConnectionString);
        var database = client.GetDatabase(mongoSettings.DatabaseName);
        _todosCollection = database.GetCollection<TodoItem>("Todos");
    }

    public async Task<List<TodoItem>> GetAllAsync() =>
        await _todosCollection.Find(_ => true).ToListAsync();

    public async Task<TodoItem?> GetByIdAsync(string id) =>
        await _todosCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(TodoItem newTodo) =>
        await _todosCollection.InsertOneAsync(newTodo);

    public async Task UpdateAsync(string id, TodoItem updatedTodo) =>
        await _todosCollection.ReplaceOneAsync(x => x.Id == id, updatedTodo);

    public async Task RemoveAsync(string id) =>
        await _todosCollection.DeleteOneAsync(x => x.Id == id);
}