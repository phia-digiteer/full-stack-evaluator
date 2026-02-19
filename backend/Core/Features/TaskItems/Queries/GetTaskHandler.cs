using System;
using System.Data.Common;
using Mediator;
using task_manager_api.Common;
using task_manager_api.Core.Contracts;

namespace task_manager_api.Core.Features.TaskItems.Queries;

public class GetTaskHandler(ITaskQuery _taskQuery) : ICommandHandler<GetTaskCommand, Result<TaskItemDto>>
{
    private readonly ITaskQuery _taskQuery = _taskQuery;

    public async ValueTask<Result<TaskItemDto>> Handle(GetTaskCommand command, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _taskQuery.GetById(command.Id);

            return Result<TaskItemDto>.Success(result);
        }
        catch (DbException ex)
        {
            return Result<TaskItemDto>.Failure(
                new Error("Database.Error", $"{ex.Message}"));
        }
    }
}
