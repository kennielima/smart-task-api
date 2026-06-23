using aspnet.Models;
using aspnet.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace aspnet.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TodosController : ControllerBase
{
    private readonly TodoService _todoService;
    public TodosController(TodoService todoService)
    {
        _todoService = todoService;
    }
    [HttpGet]
    public async Task<ActionResult<List<TodoItem>>> GetAll()
    {
        return Ok(await _todoService.GetAll());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TodoItem>> GetById(int id)
    {
        var todo = await _todoService.GetById(id);
        if (todo is null) return NotFound();
        return Ok(todo);
    }

    [HttpPost]
    public async Task<ActionResult<TodoItem>> Create(CreateTodoDto dto)
    {
        var todo = await _todoService.Create(dto.Title, dto.Description);
        return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
    }
    [HttpPut("{id}")]
    public async Task<ActionResult<TodoItem>> Update(int id, UpdateTodoDto dto)
    {
        var updated = await _todoService.Update(id, dto.Title, dto.Description, dto.IsCompleted);
        if (!updated) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<TodoItem>> Delete(int id)
    {
        var deleted = await _todoService.Delete(id);
        if (!deleted) return NotFound();
        return NoContent();
    }

}