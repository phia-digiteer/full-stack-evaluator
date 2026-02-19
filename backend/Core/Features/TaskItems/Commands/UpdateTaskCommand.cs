using Mediator;
using task_manager_api.Common;
using task_manager_api.Domain.Models;

namespace task_manager_api.Core.Features.TaskItems.Commands;

public record UpdateTaskCommand(int Id, UpdateTaskRequest Updated) : ICommand<Result<TaskItem>> { }
public record UpdateTaskRequest(int Id, string Title, bool IsDone) { }

