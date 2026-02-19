using Mediator;
using task_manager_api.Common;

namespace task_manager_api.Core.Features.TaskItems.Queries;

public record GetTaskCommand(int Id) : ICommand<Result<TaskItemDto>> { }
