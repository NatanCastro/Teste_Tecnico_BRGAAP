using TodoApp.Domain.Entities;
using TodoApp.Domain.Schemas;

namespace TodoApp.Domain.Repositories;

public interface ITodoRepository
{
    Task<(IEnumerable<Todo> Items, int TotalCount)> GetAllAsync(SearchTodoSchema searchSchema);
    Task<Todo?> GetByIdAsync(int id);
    Task UpdateAsync(Todo todo);
    Task AddRangeAsync(IEnumerable<Todo> todos);
    Task<int> CountIncompleteByUserIdAsync(int userId);
    Task ClearAllAsync();
}
