using System;
using Mediator;
using task_manager_api.Common;
using task_manager_api.Domain.Models;

namespace task_manager_api.Core.Features.Users.Queries;

public record GetUserCommand(int Id) : ICommand<Result<UserDto>> { }
