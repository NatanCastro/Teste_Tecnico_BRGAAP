using TodoApp.Application.DTOs;
using TodoApp.Domain.Entities;
using TodoApp.Domain.Exceptions;
using TodoApp.Domain.Repositories;
using TodoApp.Domain.Schemas;

namespace TodoApp.Application.Services;

public class TodoService : ITodoService
{
    private readonly ITodoRepository _todoRepository;
    private readonly IJsonPlaceholderService _jsonPlaceholderService;

    public TodoService(ITodoRepository todoRepository, IJsonPlaceholderService jsonPlaceholderService)
    {
        _todoRepository = todoRepository;
        _jsonPlaceholderService = jsonPlaceholderService;
    }

    public async Task<PagedResult<TodoDto>> GetTodosAsync(SearchTodoSchema searchSchema)
    {
        if (searchSchema.PageSize > 100)
            searchSchema.PageSize = 100;
        if (searchSchema.PageSize <= 10)
            searchSchema.PageSize = 10;
        if (searchSchema.Page <= 0)
            searchSchema.Page = 1;

        var (items, totalCount) = await _todoRepository.GetAllAsync(searchSchema);

        return new PagedResult<TodoDto>
        {
            Items = items.Select(MapToDto),
            TotalCount = totalCount,
            Page = totalCount == 0 ? 0 : searchSchema.Page,
            PageSize = searchSchema.PageSize
        };
    }

    public async Task<TodoDto> GetTodoByIdAsync(int id)
    {
        var todo = await _todoRepository.GetByIdAsync(id);
        if (todo == null)
            throw new TodoNotFoundException(id);

        return MapToDto(todo);
    }

    public async Task<TodoDto> UpdateTodoAsync(int id, UpdateTodoRequest request)
    {
        var todo = await _todoRepository.GetByIdAsync(id);
        if (todo == null)
            throw new TodoNotFoundException(id);

        // Business rule: Check if user is trying to mark a task as incomplete
        if (request.Completed == false && todo.Completed == true)
        {
            var incompleteCount = await _todoRepository.CountIncompleteByUserIdAsync(todo.UserId);
            if (incompleteCount >= 5)
                throw new MaxIncompleteTasksExceededException(todo.UserId);
        }

        todo.Completed = request.Completed;
        await _todoRepository.UpdateAsync(todo);

        return MapToDto(todo);
    }

    public async Task SyncTodosAsync()
    {
        var todos = await _jsonPlaceholderService.FetchTodosAsync();

        // Clear existing todos and add new ones
        await _todoRepository.ClearAllAsync();
        await _todoRepository.AddRangeAsync(todos);
    }

    private static TodoDto MapToDto(Todo todo)
    {
        return new TodoDto
        {
            Id = todo.Id,
            UserId = todo.UserId,
            Title = todo.Title,
            Completed = todo.Completed
        };
    }
}
