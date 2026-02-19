using System;
using System.Data.Common;
using Mediator;
using task_manager_api.Common;
using task_manager_api.Core.Contracts;
using task_manager_api.Domain.Models;

namespace task_manager_api.Core.Features.Users.Queries;

public class GetUserHandler(IUserQuery userQuery) : ICommandHandler<GetUserCommand, Result<UserDto>>
{
    private readonly IUserQuery _userQuery = userQuery;

    public async ValueTask<Result<UserDto>> Handle(GetUserCommand command, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _userQuery.GetById(command.Id);
            if (result == null)
                return Result<UserDto>.Failure(
                    new Error("User.NotExists", "User not found."));

            return Result<UserDto>.Success(result);
        }
        catch (DbException ex)
        {
            return Result<UserDto>.Failure(
                    new Error("Database.Error", $"Database error: {ex.Message}"));
        }
    }
}
