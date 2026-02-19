using System;
using System.Data.Common;
using System.Runtime.CompilerServices;
using Mediator;
using task_manager_api.Common;
using task_manager_api.Core.Contracts;
using task_manager_api.Domain.Models;

namespace task_manager_api.Core.Features.TaskItems.Commands;

public class UpdateTaskHandler(ITaskRepository taskRepository) : ICommandHandler<UpdateTaskCommand, Result<TaskItem>>
{
    private readonly ITaskRepository _taskRepository = taskRepository;

    public async ValueTask<Result<TaskItem>> Handle(UpdateTaskCommand command, CancellationToken cancellationToken)
    {
        try
        {
            TaskItem task = new()
            {
                Id = command.Id,
                Title = command.Updated.Title,
                IsDone = command.Updated.IsDone
            };

            await _taskRepository.UpdateAsync(command.Id, task!);
            return Result<TaskItem>.Success(task!);
        }
        catch (DbException ex)
        {
            return Result<TaskItem>.Failure(
                new Error("Database.Error", $"{ex.Message}")
            );
        }
    }
}
