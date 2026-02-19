using System;
using task_manager_api.Core.Features.Users.Queries;

namespace task_manager_api.Core.Contracts;

public interface IUserQuery
{
    Task<List<UserDto>> GetAll();
    Task<UserDto> GetById(int id);
    Task<UserDto> GetByIdWithTasks(int id);
}
