using System;
using task_manager_api.Common;

namespace task_manager_api.Domain.Models;

public static class PasswordValidator
{
    public static Result<string> Validate(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return Result<string>.Failure(
                new Error("Password.Empty", "Password cannot be empty."));

        if (password.Length < 8)
            return Result<string>.Failure(
                new Error("Password.Length", "Password must be at least 8 characters."));

        if (!password.Any(char.IsUpper))
            return Result<string>.Failure(
                new Error("Password.Uppercase", "Password must contain an uppercase letter."));

        if (!password.Any(char.IsLower))
            return Result<string>.Failure(
                new Error("Password.Lowercase", "Password must contain a lowercase letter."));

        if (!password.Any(char.IsDigit))
            return Result<string>.Failure(
                new Error("Password.Digit", "Password must contain a digit."));

        if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
            return Result<string>.Failure(
                new Error("Password.Special", "Password must contain a special character."));

        return Result<string>.Success(password);
    }
}
