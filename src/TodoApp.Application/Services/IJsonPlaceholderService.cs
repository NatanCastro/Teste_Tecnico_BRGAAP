using TodoApp.Domain.Entities;

namespace TodoApp.Application.Services;

public interface IJsonPlaceholderService
{
    Task<IEnumerable<Todo>> FetchTodosAsync();
}
