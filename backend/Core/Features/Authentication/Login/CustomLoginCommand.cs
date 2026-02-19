
using Mediator;
using task_manager_api.Common;
using task_manager_api.Core.Features.Users.Queries;

namespace task_manager_api.Core.Features.Authentication.Login;

public record CustomLoginCommand(string Email, string Password) : ICommand<Result<UserDto>>
{

}
