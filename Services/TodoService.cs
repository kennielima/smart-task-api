using aspnet.Data;
using aspnet.Models;
using Microsoft.EntityFrameworkCore;
namespace aspnet.Services;

public class TodoService
{
    private readonly AppDbContext _context;
    public TodoService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<List<TodoItem>> GetAll()
    {
        // throw new Exception("Test error");
        return await _context.Todos.ToListAsync();
    }
    public async Task<TodoItem?> GetById(int id) => await _context.Todos.FindAsync(id);
    public async Task<TodoItem?> Create(string title, string? description)
    {
        var todo = new TodoItem
        {
            Title = title,
            Description = description,
        };
        _context.Todos.Add(todo);
        await _context.SaveChangesAsync();
        return todo;
    }

    public async Task<bool> Delete(int id)
    {
        var todo = await GetById(id);
        if (todo is null) return false;
        _context.Todos.Remove(todo);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Update(int id, string title, string? description, bool isCompleted)
    {
        var todo = await GetById(id);
        if (todo is null) return false;
        todo.Title = title;
        todo.Description = description;
        todo.IsCompleted = isCompleted;
        await _context.SaveChangesAsync();
        return true;
    }
}