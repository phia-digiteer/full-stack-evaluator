using System;
using task_manager_api.Common;

namespace task_manager_api.Domain.Models;

public class EmailValidator
{
    public static Result<string> Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return Result<string>.Failure(
                new Error("User.Email.Empty", "email cannot be empty."));

        if (!value.Contains('@'))
            return Result<string>.Failure(
               new Error("User.Email.Invalid", "Invalid email format."));


        return Result<string>.Success(value);

    }
}
