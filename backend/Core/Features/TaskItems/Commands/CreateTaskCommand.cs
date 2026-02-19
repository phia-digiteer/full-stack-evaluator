
using Mediator;
using Microsoft.AspNetCore.Mvc;
using task_manager_api.Common;
using task_manager_api.Domain.Models;

namespace task_manager_api.Core.Features.TaskItems.Commands;

public record CreateTaskCommand(int UserId, string Title, bool IsDone) : ICommand<Result<TaskItem>> { }
