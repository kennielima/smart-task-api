using aspnet.Data;
using aspnet.Models;
using Microsoft.EntityFrameworkCore;
using SQLitePCL;
namespace aspnet.Services;

public class TodoService
{
    private readonly AppDbContext _context;
    public TodoService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<TodoItem>> GetAll(int userId, bool? completed)
    {
        var query = _context.Todos.Where(t => t.UserId == userId);
        if (completed.HasValue)
            query = query.Where(t => t.IsCompleted == completed.Value);
        return await query.ToListAsync();
    }

    public async Task<TodoItem?> GetById(int id, int userId) =>
    await _context.Todos.FirstOrDefaultAsync(todo => todo.UserId == userId && todo.Id == id);

    public async Task<TodoItem?> Create(string title, string? description, int userId)
    {
        var todo = new TodoItem
        {
            Title = title,
            Description = description,
            UserId = userId
        };
        _context.Todos.Add(todo);
        await _context.SaveChangesAsync();
        return todo;
    }

    public async Task<bool> Delete(int id, int userId)
    {
        var todo = await GetById(id, userId);
        if (todo is null) return false;
        _context.Todos.Remove(todo);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Update(int id, int userId, string title, string? description, bool isCompleted)
    {
        var todo = await GetById(id, userId);
        if (todo is null) return false;
        todo.Title = title;
        todo.Description = description;
        todo.IsCompleted = isCompleted;
        await _context.SaveChangesAsync();
        return true;
    }
}