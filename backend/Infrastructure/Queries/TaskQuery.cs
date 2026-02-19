using System;
using Microsoft.EntityFrameworkCore;
using task_manager_api.Core.Contracts;
using task_manager_api.Core.Features.TaskItems.Queries;
using task_manager_api.Infrastructure.Data;

namespace task_manager_api.Infrastructure.Queries;

public class TaskQuery(ApplicationDbContext context) : ITaskQuery
{
    private readonly ApplicationDbContext _context = context;

    public async Task<List<TaskItemDto>> GetAll()
    {

        var tasks = await _context.Tasks
            .Select(p => new TaskItemDto
            {
                Id = p!.Id,
                Title = p!.Title,
                IsDone = p.IsDone,
                UserId = p!.UserId
            })
            .ToListAsync();

        return tasks;
    }

    public async Task<TaskItemDto> GetById(int id)
    {

        var task = await _context.Tasks
            .Select(p => new TaskItemDto
            {
                Id = p!.Id,
                Title = p!.Title,
                IsDone = p.IsDone,
                UserId = p!.UserId
            })
            .SingleOrDefaultAsync(p => p.Id == id);

        return task!;
    }
}
