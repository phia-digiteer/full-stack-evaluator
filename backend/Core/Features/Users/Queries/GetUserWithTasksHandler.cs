using System;
using Mediator;
using task_manager_api.Common;
using task_manager_api.Core.Contracts;

namespace task_manager_api.Core.Features.Users.Queries;

public class GetUserWithTasksHandler(IUserQuery userQuery) : ICommandHandler<GetUserWithTasksCommand, Result<UserDto>>
{
    private readonly IUserQuery _userQuery = userQuery;
    public async ValueTask<Result<UserDto>> Handle(GetUserWithTasksCommand command, CancellationToken cancellationToken)
    {
        var result = await _userQuery.GetByIdWithTasks(command.Id);
        if (result == null)
            return Result<UserDto>.Failure(
                new Error("User.Tasks.Empty", "No Tasks available."));

        return Result<UserDto>.Success(result);
    }
}
