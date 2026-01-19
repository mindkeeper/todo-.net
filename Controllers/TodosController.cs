using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.DTOs;
using TodoApi.Models;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController : ControllerBase
    {
        private readonly TodoDbContext _context;

        public TodosController(TodoDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves all to-do items
        /// </summary>
        /// <returns>A list of all to-do items</returns>
        /// <response code="200">Returns the list of to-do items</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<TodoItemDto>>> GetTodos()
        {
            var todos = await _context.TodoItems
                .Select(t => new TodoItemDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    IsCompleted = t.IsCompleted
                })
                .ToListAsync();

            return Ok(todos);
        }

        /// <summary>
        /// Retrieves a specific to-do item by ID
        /// </summary>
        /// <param name="id">The ID of the to-do item</param>
        /// <returns>The requested to-do item</returns>
        /// <response code="200">Returns the to-do item</response>
        /// <response code="404">If the to-do item is not found</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TodoItemDto>> GetTodo(int id)
        {
            var todo = await _context.TodoItems.FindAsync(id);

            if (todo == null)
            {
                return NotFound(new { message = $"Todo with ID {id} not found" });
            }

            var dto = new TodoItemDto
            {
                Id = todo.Id,
                Title = todo.Title,
                IsCompleted = todo.IsCompleted
            };

            return Ok(dto);
        }

        /// <summary>
        /// Creates a new to-do item
        /// </summary>
        /// <param name="dto">The to-do item to create</param>
        /// <returns>The created to-do item</returns>
        /// <response code="201">Returns the newly created to-do item</response>
        /// <response code="400">If the request data is invalid</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TodoItemDto>> CreateTodo(CreateTodoItemDto dto)
        {
            var todo = new TodoItem
            {
                Title = dto.Title,
                IsCompleted = dto.IsCompleted
            };

            _context.TodoItems.Add(todo);
            await _context.SaveChangesAsync();

            var responseDto = new TodoItemDto
            {
                Id = todo.Id,
                Title = todo.Title,
                IsCompleted = todo.IsCompleted
            };

            return CreatedAtAction(nameof(GetTodo), new { id = todo.Id }, responseDto);
        }

        /// <summary>
        /// Updates an existing to-do item
        /// </summary>
        /// <param name="id">The ID of the to-do item to update</param>
        /// <param name="dto">The updated to-do item data</param>
        /// <returns>No content</returns>
        /// <response code="204">If the update was successful</response>
        /// <response code="400">If the request data is invalid</response>
        /// <response code="404">If the to-do item is not found</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateTodo(int id, UpdateTodoItemDto dto)
        {
            var todo = await _context.TodoItems.FindAsync(id);

            if (todo == null)
            {
                return NotFound(new { message = $"Todo with ID {id} not found" });
            }

            todo.Title = dto.Title;
            todo.IsCompleted = dto.IsCompleted;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Deletes a to-do item
        /// </summary>
        /// <param name="id">The ID of the to-do item to delete</param>
        /// <returns>No content</returns>
        /// <response code="204">If the deletion was successful</response>
        /// <response code="404">If the to-do item is not found</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteTodo(int id)
        {
            var todo = await _context.TodoItems.FindAsync(id);

            if (todo == null)
            {
                return NotFound(new { message = $"Todo with ID {id} not found" });
            }

            _context.TodoItems.Remove(todo);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
