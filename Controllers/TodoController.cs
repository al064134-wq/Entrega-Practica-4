using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApi.Data;
using TodoListApi.Models;

namespace TodoListApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController(TodoContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoItem>>> GetTodoItems(
        [FromQuery] bool? isComplete = null,
        [FromQuery] string? title = null,
        [FromQuery] DateTime? createdAt = null)
    {
        var query = context.TodoItems.AsQueryable();

        if (isComplete.HasValue)
            query = query.Where(t => t.IsCompleted == isComplete.Value);

        if (!string.IsNullOrEmpty(title))
            query = query.Where(t => t.Title.Contains(title));

        if (createdAt.HasValue)
            query = query.Where(t => t.CreatedAt.Date == createdAt.Value.Date);

        return await query.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TodoItem>> GetTodoItem(Guid id)
    {
        var todoItem = await context.TodoItems.FindAsync(id);

        if (todoItem == null)
            return NotFound();

        return todoItem;
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutTodoItem(Guid id, UpdateTodoItemDTO dto)
    {
        var todoItem = await context.TodoItems.FindAsync(id);
        if (todoItem == null)
            return NotFound();

        todoItem.Title = dto.Title;
        todoItem.Description = dto.Description;
        todoItem.IsCompleted = dto.IsCompleted;
        todoItem.UpdatedAt = DateTime.UtcNow;

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw;
        }

        return NoContent();
    }

    [HttpPost]
    public async Task<ActionResult<TodoItem>> PostTodoItem(CreateTodoItemDTO dto)
    {
        var todoItem = new TodoItem
        {
            Title = dto.Title,
            Description = dto.Description,
            IsCompleted = dto.IsCompleted
        };

        context.TodoItems.Add(todoItem);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTodoItem), new { id = todoItem.Id }, todoItem);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> PatchTodoItem(Guid id, [FromBody] PatchTodoItemDTO dto)
    {
        var todoItem = await context.TodoItems.FindAsync(id);
        if (todoItem == null)
            return NotFound();

        if (!string.IsNullOrEmpty(dto.Title))
            todoItem.Title = dto.Title;

        if (dto.Description != null)
            todoItem.Description = dto.Description;

        if (dto.IsCompleted.HasValue)
            todoItem.IsCompleted = dto.IsCompleted.Value;

        todoItem.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTodoItem(Guid id)
    {
        var todoItem = await context.TodoItems.FindAsync(id);
        if (todoItem == null)
            return NotFound();

        context.TodoItems.Remove(todoItem);
        await context.SaveChangesAsync();

        return NoContent();
    }
}