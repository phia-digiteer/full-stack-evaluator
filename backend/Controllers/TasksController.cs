using System.Security.Claims;
using System.Threading.Tasks;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using task_manager_api.Core.Features.TaskItems.Commands;
using task_manager_api.Core.Features.TaskItems.Queries;
using task_manager_api.Domain.Models;
using task_manager_api.Infrastructure.Data;


/***

    Applied CQRS pattern for better 
    readability and seperation of concerns.

    by: Kevin F. Macalalag

***/
namespace TaskManager.API
{
    [Authorize]
    [Route("api/tasks")]
    [ApiController]
    public class TasksController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized("Invalid token");

            var result = await _mediator.Send(new GetTasksCommand());
            if (!result.IsSuccess)
                return BadRequest();

            return Ok(result.Data!);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTaskRequest request)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized("Invalid token");

            var result = await _mediator.Send(
                new CreateTaskCommand(request.UserId, request.Title, request.IsDone));

            if (!result.IsSuccess)
                return BadRequest();

            return CreatedAtAction(nameof(Get), new { id = result.Data!.Id }, result.Data!);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskRequest updated)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized("Invalid token");

            var result = await _mediator.Send(new UpdateTaskCommand(id, updated));
            if (!result.IsSuccess)
                return BadRequest();

            return Ok(result.Data!);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized("Invalid token");

            if (id < 0)
                return BadRequest();

            return Ok(await _mediator.Send(new DeleteTaskCommand(id)));
        }
    }

    public record CreateTaskRequest(int UserId, string Title, bool IsDone) { }
}
