using System;
using task_manager_api.Core.Features.Users.Queries;

namespace task_manager_api.Core.Contracts;

public interface ICustomLoginService
{

    Task<UserDto> Login(string email, string password);
}
