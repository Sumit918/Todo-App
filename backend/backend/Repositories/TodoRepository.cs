using backend.Models;
using backend.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace backend.Repositories
{
    public class TodoRepository : ITodoRepository
    {
        private readonly IMongoCollection<TodoItem> _todos;

        public TodoRepository(MongoDbSettings settings)
        {
            var client = new MongoClient(settings.ConnectionString);
            var database = client.GetDatabase(settings.DatabaseName);
            _todos = database.GetCollection<TodoItem>(settings.TodosCollectionName);
        }

        public async Task<List<TodoItem>> GetAllAsync()
        {
            return await _todos.Find(_ => true).SortByDescending(t => t.CreatedAt).ToListAsync();
        }

        public async Task<TodoItem?> GetByIdAsync(string id)
        {
            return await _todos.Find(t => t.Id == id).FirstOrDefaultAsync();
        }

        public async Task<TodoItem> CreateAsync(TodoItem todo)
        {
            await _todos.InsertOneAsync(todo);
            return todo;
        }

        public async Task<bool> UpdateAsync(string id, TodoItem updatedTodo)
        {
            var result = await _todos.ReplaceOneAsync(t => t.Id == id, updatedTodo);
            return result.IsAcknowledged && result.ModifiedCount > 0;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var result = await _todos.DeleteOneAsync(t => t.Id == id);
            return result.IsAcknowledged && result.DeletedCount > 0;
        }
    }
}
