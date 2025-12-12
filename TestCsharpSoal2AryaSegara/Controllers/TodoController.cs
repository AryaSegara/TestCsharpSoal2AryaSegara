using Microsoft.AspNetCore.Mvc;
using TestCsharpSoal2AryaSegara.Services;
using static TestCsharpSoal2AryaSegara.Models.TodoRequest;

namespace TestCsharpSoal2AryaSegara.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService _todoService;

        public TodoController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var todos = _todoService.GetAll();
            return Ok(todos);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var todo = _todoService.GetById(id);
            if (todo == null)
            {
                return NotFound(new { message = $"Todo with ID {id} not found" });
            }
            return Ok(todo);
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateTodoRequest request)
        {
            // Validasi: Title wajib diisi
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest(new { message = "Title is required" });
            }

            var todo = _todoService.Create(request.Title);

            // Return 201 Created dengan location header
            return CreatedAtAction(
                nameof(GetById),
                new { id = todo.Id },
                todo
            );
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] UpdateTodoRequest request)
        {
            // Validasi: Title wajib diisi
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest(new { message = "Title is required" });
            }

            var success = _todoService.Update(id, request.Title, request.IsCompleted);
            if (!success)
            {
                return NotFound(new { message = $"Todo with ID {id} not found" });
            }

            return Ok(new { message = $"Todo with ID {id} updated successfully" });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _todoService.Delete(id);
            if (!success)
            {
                return NotFound(new { message = $"Todo with ID {id} not found" });
            }

            return NoContent();
        }
    
    }
}
