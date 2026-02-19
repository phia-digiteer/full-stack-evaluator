using System;
using System.Data.Common;
using Mediator;
using task_manager_api.Common;
using task_manager_api.Core.Contracts;
using task_manager_api.Domain.Models;

namespace task_manager_api.Core.Features.Users.Commands;

/***
    I Created a simple handler showcasing
    how seperation of concern works in clean architecture

    ----
    User.Create -> Immutable object in which handles the business rule and invariants.
    no more user.Email = email (possible leak).

    UserRepository -> once user data are valid, it can now save to db


    By: Kevin F. Macalalag


***/
public class CreateUserHandler(IUserRepository userRepository) : ICommandHandler<CreateUserCommand, Result<User>>
{
    private readonly IUserRepository _userRepository = userRepository;

    public async ValueTask<Result<User>> Handle(CreateUserCommand command, CancellationToken cancellationToken)
    {
        try
        {
            var user = User.Create(command.Email, command.Password);

            if (!user.IsSuccess)
                return Result<User>.Failure(user.Error!);

            await _userRepository.CreateAsync(user.Data!);
            return Result<User>.Success(user.Data!);
        }
        catch (DbException ex)
        {
            return Result<User>.Failure(
                new Error("Database.Error", $"Database error: {ex.Message}"));
        }

    }
}
