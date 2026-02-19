using System;
using System.Net;
using Mediator;
using Microsoft.AspNetCore.Mvc;
using task_manager_api.Core.Features.Authentication.Login;

namespace task_manager_api.Controllers;

[Route("api/accounts")]
[ApiController]
public class LoginController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpPost("/login")]
    public async Task<IActionResult> Create([FromBody] LoginRequest request)
    {

        var result = await _mediator.Send(
            new CustomLoginCommand(request.Email, request.Password));


        if (!result.IsSuccess)
            return Unauthorized("Incorrect Email or Password.");


        Response.Cookies.Append("jwt", result.Data!.Token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddHours(2)
        });

        return Ok(result.Data!); ;
    }
}
public record LoginRequest(string Email, string Password) { }

