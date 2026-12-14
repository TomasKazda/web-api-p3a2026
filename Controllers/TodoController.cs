using Microsoft.AspNetCore.Mvc;
using WebApi1.Services;
using WebApi1.Models;
using WebApi1.Dtos;

namespace WebApi1.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TodosController(DbSimulate dbSimulate) : ControllerBase
    {
        //private readonly DbSimulate _dbSimulate = dbSimulate;

        [HttpGet]
        public ActionResult<PaginateResponse> GetAllTodos()
        {
            if (dbSimulate.TodoItems == null || !dbSimulate.TodoItems.Any())
            {
                return NotFound("No todo items found.");
            };

            var metadata = new PaginateMetadata(1, 10, (int)Math.Ceiling(dbSimulate.TodoItems.Count() / 10.0));
            return Ok(new PaginateResponse(dbSimulate.TodoItems.Select(t => new TodoResponse(t.Id, t.Title, t.Description, t.IsCompleted, t.CreatedAt, t.CompletedAt)).ToList(), metadata));
        }

        [HttpGet("{id:int}")]
        public ActionResult<TodoResponse> GetSingleTodo(int id)
        {
            var todoItem = dbSimulate.TodoItems.FirstOrDefault(t => t.Id == id);
            if (todoItem == null)
            {
                return NotFound($"Todo item with ID {id} not found.");
            }
            return Ok(todoItem);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteTodo(int id)
        {
            var todoItem = dbSimulate.TodoItems.FirstOrDefault(t => t.Id == id);
            if (todoItem == null)
            {
                return NotFound($"Todo item with ID {id} not found.");
            }
            dbSimulate.TodoItems.Remove(todoItem);
            return NoContent();
        }
    }
}
