using System;
using task_manager_api.Core.Features.Users.Queries;
using task_manager_api.Domain.Models;

namespace task_manager_api.Core.Contracts;

public interface IUserRepository
{
    Task<User> GetById(int id);
    Task CreateAsync(User user);
    Task UpdateAsync(User user);
    Task DeleteAsync(User user);

}
