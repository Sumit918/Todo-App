using backend.Models;

namespace backend.Repositories
{
    public interface ITodoRepository
    {
        Task<List<TodoItem>> GetAllAsync();
        Task<TodoItem?> GetByIdAsync(string id);
        Task<TodoItem> CreateAsync(TodoItem todo);
        Task<bool> UpdateAsync(string id, TodoItem updatedTodo);
        Task<bool> DeleteAsync(string id);
    }
}
