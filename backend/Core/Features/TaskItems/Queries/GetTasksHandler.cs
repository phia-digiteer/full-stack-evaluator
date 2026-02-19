using System;
using System.Data.Common;
using Mediator;
using Sprache;
using task_manager_api.Common;
using task_manager_api.Core.Contracts;
using task_manager_api.Domain.Models;

namespace task_manager_api.Core.Features.TaskItems.Queries;

public class GetTasksHandler(ITaskQuery taskQuery) : ICommandHandler<GetTasksCommand, Result<List<TaskItemDto>>>
{
    private readonly ITaskQuery _taskQuery = taskQuery;

    public async ValueTask<Result<List<TaskItemDto>>> Handle(GetTasksCommand command, CancellationToken cancellationToken)
    {
        try
        {
            var tasks = await _taskQuery.GetAll();
            return Result<List<TaskItemDto>>.Success(tasks);
        }
        catch (DbException ex)
        {
            return Result<List<TaskItemDto>>.Failure(
                new Error("Database.Error", $"{ex.Message}"));

        }
    }
}
