using System;
using Mediator;
using Sprache;
using task_manager_api.Common;
using task_manager_api.Common.helpers;
using task_manager_api.Core.Contracts;
using task_manager_api.Core.Features.Users.Queries;

namespace task_manager_api.Core.Features.Authentication.Login;

public class CustomLoginHandler(ICustomLoginService loginService,
     IJwtService tokenService) : ICommandHandler<CustomLoginCommand, Result<UserDto>>
{
    private readonly ICustomLoginService _loginService = loginService;
    private readonly IJwtService _tokenService = tokenService;

    public async ValueTask<Result<UserDto>> Handle(CustomLoginCommand command, CancellationToken cancellationToken)
    {
        var result = await _loginService.Login(command.Email, command.Password.Hash());
        if (result == null)
            return Result<UserDto>.Failure(
                new Error("Login.Failed", "Invalid email or password."));

        var token = _tokenService.GenerateToken(result.Id.ToString(), result.Email);
        return Result<UserDto>.Success(new UserDto
        {
            Token = token,
            Id = result.Id,
            Email = result.Email,
            Tasks = result.Tasks
        });
    }
}
