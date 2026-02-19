using System;
using Microsoft.EntityFrameworkCore;
using task_manager_api.Core.Contracts;
using task_manager_api.Core.Features.TaskItems.Queries;
using task_manager_api.Core.Features.Users.Queries;
using task_manager_api.Infrastructure.Data;

namespace task_manager_api.Infrastructure.Queries;

public class UserQuery(ApplicationDbContext context) : IUserQuery
{
    private readonly ApplicationDbContext _context = context;

    public Task<List<UserDto>> GetAll()
    {
        throw new NotImplementedException();
    }

    public async Task<UserDto> GetById(int id)
    {
        var user = await _context.Users
            .Include(p => p.Tasks)
            .Select(p => new UserDto
            {
                Id = p.Id,
                Email = p.Email,
            })
            .SingleOrDefaultAsync(p => p.Id == id);

        return user!;
    }

    public async Task<UserDto> GetByIdWithTasks(int id)
    {
        var user = await _context.Users
            .Include(p => p.Tasks)
            .Select(p => new UserDto
            {
                Id = p.Id,
                Email = p.Email,
                Tasks = p.Tasks.Select(t =>
                new TaskItemDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    IsDone = t.IsDone
                }).ToList()
            })
            .SingleOrDefaultAsync(p => p.Id == id);

        return user!;
    }
}
