using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoCrud.Data;
using TodoCrud.Models;

namespace TodoCrud.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TodoController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetForListing")]
        public async Task<ActionResult<IEnumerable<Todo>>> GetForListing()
        {
            try
            {
                var todos = await _context.Todos
                    .OrderByDescending(t => t.AddDate)
                    .ToListAsync();
                return Ok(todos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving todos.", error = ex.Message });
            }
        }

        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<Todo>> GetById(int id)
        {
            try
            {
                var todo = await _context.Todos.FindAsync(id);

                if (todo == null)
                {
                    return NotFound(new { message = $"Todo with ID {id} not found." });
                }

                return Ok(todo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving the todo.", error = ex.Message });
            }
        }

        [HttpPost("AddEdit")]
        public async Task<ActionResult<Todo>> AddEdit([FromBody] Todo todo)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (todo.ID == 0)
                {
                    todo.AddDate = DateTime.Now;
                    _context.Todos.Add(todo);
                    await _context.SaveChangesAsync();
                    return CreatedAtAction(nameof(GetById), new { id = todo.ID }, todo);
                }
                else
                {
                    var existingTodo = await _context.Todos.FindAsync(todo.ID);
                    if (existingTodo == null)
                    {
                        return NotFound(new { message = $"Todo with ID {todo.ID} not found." });
                    }

                    existingTodo.Title = todo.Title;
                    existingTodo.Desc = todo.Desc;
                    existingTodo.StartDate = todo.StartDate;
                    existingTodo.EndDate = todo.EndDate;
                    existingTodo.Status = todo.Status;
                    existingTodo.Priority = todo.Priority;
                    existingTodo.TotalSpentTime = todo.TotalSpentTime;

                    await _context.SaveChangesAsync();
                    return Ok(existingTodo);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while saving the todo.", error = ex.Message });
            }
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var todo = await _context.Todos.FindAsync(id);
                if (todo == null)
                {
                    return NotFound(new { message = $"Todo with ID {id} not found." });
                }

                _context.Todos.Remove(todo);
                await _context.SaveChangesAsync();

                return Ok(new { message = $"Todo with ID {id} has been deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the todo.", error = ex.Message });
            }
        }
    }
}
