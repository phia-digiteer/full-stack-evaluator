using System.Security.Claims;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using task_manager_api.Core.Features.Users.Commands;
using task_manager_api.Core.Features.Users.Queries;
using TaskManager.API;

namespace task_manager_api.Controllers
{
    [Authorize]
    [Route("api/users")]
    [ApiController]
    public class UserController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized("Invalid token");

            var result = await _mediator.Send(new GetUserCommand(id));
            if (!result.IsSuccess)
                return BadRequest();

            return Ok(result.Data!);
        }
        [HttpGet("{id}/tasks")]
        public async Task<IActionResult> GetByIdWithTasks(int id)
        {
            var result = await _mediator.Send(new GetUserWithTasksCommand(id));
            if (!result.IsSuccess)
                return BadRequest();

            return Ok(result.Data!);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserRequest request)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized("Invalid token");

            var result = await _mediator.Send(
                new CreateUserCommand(request.Email, request.Password));

            if (!result.IsSuccess)
                return BadRequest();

            return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data!);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UserRequest updated)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userId == null)
                return Unauthorized("Invalid token");

            var result = await _mediator.Send(new UpdateEmailCommand(id, updated.Email));
            if (!result.IsSuccess)
                return BadRequest();

            return Ok(result.Data!);
        }
    }

    public class UserRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
