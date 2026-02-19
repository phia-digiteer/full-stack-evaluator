using System;
using Mediator;
using task_manager_api.Common;
using task_manager_api.Core.Contracts;

namespace task_manager_api.Core.Features.TaskItems.Commands;

public class DeleteTaskHandler(ITaskRepository taskRepository) : ICommandHandler<DeleteTaskCommand, Result>
{
    private readonly ITaskRepository _taskRepository = taskRepository;

    public async ValueTask<Result> Handle(DeleteTaskCommand command, CancellationToken cancellationToken)
    {
        await _taskRepository.DeleteAsync(command.Id);
        return Result.Success();
    }
}
