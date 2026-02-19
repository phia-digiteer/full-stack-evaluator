using System.Data.Common;
using Mediator;
using task_manager_api.Common;
using task_manager_api.Core.Contracts;
using task_manager_api.Domain.Models;

namespace task_manager_api.Core.Features.TaskItems.Commands;

public class CreateTaskHandler(ITaskRepository taskRepository) : ICommandHandler<CreateTaskCommand, Result<TaskItem>>
{
    private readonly ITaskRepository _taskRepository = taskRepository;

    public async ValueTask<Result<TaskItem>> Handle(CreateTaskCommand command, CancellationToken cancellationToken)
    {
        try
        {
            TaskItem task = new()
            {
                UserId = command.UserId,
                Title = command.Title,
                IsDone = command.IsDone
            };

            await _taskRepository.CreateAsync(task);
            return Result<TaskItem>.Success(task);
        }
        catch (DbException ex)
        {
            return Result<TaskItem>.Failure(
                new Error("Database.Error", $"{ex.Message}"));
        }
    }
}
