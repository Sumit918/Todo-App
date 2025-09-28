using backend.DTOs;
using backend.Models;
using backend.Repositories;

namespace backend.Service
{
    public class TodoService
    {
        private readonly ITodoRepository _repo;

        public TodoService(ITodoRepository repo)
        {
            _repo = repo;
        }

        public Task<List<TodoItem>> GetAllAsync() => _repo.GetAllAsync();

        public Task<TodoItem?> GetByIdAsync(string id) => _repo.GetByIdAsync(id);

        public async Task<TodoItem> CreateAsync(CreateTodoDto dto)
        {
            var todo = new TodoItem
            {
                Title = dto.Title,
                Description = dto.Description
            };

            return await _repo.CreateAsync(todo);
        }

        public async Task<bool> UpdateAsync(string id, UpdateTodoDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing is null) return false;

            existing.Title = dto.Title;
            existing.Description = dto.Description;
            existing.IsCompleted = dto.IsCompleted;

            return await _repo.UpdateAsync(id, existing);
        }

        public Task<bool> DeleteAsync(string id) => _repo.DeleteAsync(id);
    }
}
