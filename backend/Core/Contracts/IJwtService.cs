using System;

namespace task_manager_api.Core.Contracts;

public interface IJwtService
{
    string GenerateToken(string userId, string email);
}
