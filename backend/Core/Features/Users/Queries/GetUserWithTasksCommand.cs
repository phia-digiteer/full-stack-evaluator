using System;
using Mediator;
using task_manager_api.Common;

namespace task_manager_api.Core.Features.Users.Queries;

public record GetUserWithTasksCommand(int Id) : ICommand<Result<UserDto>> { }