using System;
using System.Data.Common;
using Mediator;
using task_manager_api.Common;
using task_manager_api.Core.Contracts;
using task_manager_api.Domain.Models;

namespace task_manager_api.Core.Features.Users.Commands;

public class UpdateEmailHandler(IUserRepository userRepository) : ICommandHandler<UpdateEmailCommand, Result<User>>
{
    private readonly IUserRepository _userRepository = userRepository;

    public async ValueTask<Result<User>> Handle(UpdateEmailCommand command, CancellationToken cancellationToken)
    {
        try
        {
            var existingUser = await _userRepository.GetById(command.Id);
            var user = User.UpdateEmail(existingUser, command.Email);
            if (!user.IsSuccess)
                return Result<User>.Failure(user.Error!);

            await _userRepository.UpdateAsync(user.Data!);
            return Result<User>.Success(user.Data!);
        }
        catch (DbException ex)
        {
            return Result<User>.Failure(new Error("Database.Error", $"Database error: {ex.Message}"));
        }
    }
}
