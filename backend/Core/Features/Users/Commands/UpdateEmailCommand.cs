using System;
using Mediator;
using task_manager_api.Common;
using task_manager_api.Domain.Models;

namespace task_manager_api.Core.Features.Users.Commands;

public record UpdateEmailCommand(int Id, string Email) : ICommand<Result<User>> { }
