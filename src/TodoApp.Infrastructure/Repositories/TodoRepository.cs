using Microsoft.EntityFrameworkCore;
using TodoApp.Domain.Entities;
using TodoApp.Domain.Repositories;
using TodoApp.Domain.Schemas;
using TodoApp.Infrastructure.Persistence;

namespace TodoApp.Infrastructure.Repositories;

public class TodoRepository : ITodoRepository
{
    private readonly TodoDbContext _context;

    public TodoRepository(TodoDbContext context)
    {
        _context = context;
    }

    public async Task<(IEnumerable<Todo> Items, int TotalCount)> GetAllAsync(SearchTodoSchema searchSchema)
    {
        IQueryable<Todo> query = _context.Todos;

        // Apply filtering
        if (!string.IsNullOrWhiteSpace(searchSchema.Title))
        {
            query = query.Where(t => t.Title.Contains(searchSchema.Title));
        }

        // Get total count before pagination
        var totalCount = await query.CountAsync();

        // Apply sorting
        query = searchSchema.SortBy switch
        {
            SearchTodoSchemaSortByEnum.Id => searchSchema.OrderBy == SearchTodoSchemaOrderByEnum.Asc 
                ? query.OrderBy(t => t.Id) 
                : query.OrderByDescending(t => t.Id),
            
            SearchTodoSchemaSortByEnum.UserId => searchSchema.OrderBy == SearchTodoSchemaOrderByEnum.Asc 
                ? query.OrderBy(t => t.UserId) 
                : query.OrderByDescending(t => t.UserId),
            
            SearchTodoSchemaSortByEnum.Title => searchSchema.OrderBy == SearchTodoSchemaOrderByEnum.Asc 
                ? query.OrderBy(t => t.Title) 
                : query.OrderByDescending(t => t.Title),
            
            SearchTodoSchemaSortByEnum.IsCompleted => searchSchema.OrderBy == SearchTodoSchemaOrderByEnum.Asc 
                ? query.OrderBy(t => t.Completed) 
                : query.OrderByDescending(t => t.Completed),
            
            _ => query.OrderBy(t => t.Id)
        };

        // Apply pagination
        var items = await query
            .Skip((searchSchema.Page - 1) * searchSchema.PageSize)
            .Take(searchSchema.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<Todo?> GetByIdAsync(int id)
    {
        return await _context.Todos.FindAsync(id);
    }

    public async Task UpdateAsync(Todo todo)
    {
        _context.Todos.Update(todo);
        await _context.SaveChangesAsync();
    }

    public async Task AddRangeAsync(IEnumerable<Todo> todos)
    {
        await _context.Todos.AddRangeAsync(todos);
        await _context.SaveChangesAsync();
    }

    public async Task<int> CountIncompleteByUserIdAsync(int userId)
    {
        return await _context.Todos
            .Where(t => t.UserId == userId && !t.Completed)
            .CountAsync();
    }

    public async Task ClearAllAsync()
    {
        _context.Todos.RemoveRange(_context.Todos);
        await _context.SaveChangesAsync();
    }
}
