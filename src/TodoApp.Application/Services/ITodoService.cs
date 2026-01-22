using TodoApp.Application.DTOs;
using TodoApp.Domain.Schemas;

namespace TodoApp.Application.Services;

public interface ITodoService
{
    Task<PagedResult<TodoDto>> GetTodosAsync(SearchTodoSchema searchSchema);
    Task<TodoDto> GetTodoByIdAsync(int id);
    Task<TodoDto> UpdateTodoAsync(int id, UpdateTodoRequest request);
    Task SyncTodosAsync();
}
