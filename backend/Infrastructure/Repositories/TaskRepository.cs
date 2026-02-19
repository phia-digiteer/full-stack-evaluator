using System;
using Microsoft.EntityFrameworkCore;
using task_manager_api.Core.Contracts;
using task_manager_api.Core.Features.TaskItems.Queries;
using task_manager_api.Domain.Models;
using task_manager_api.Infrastructure.Data;

namespace task_manager_api.Infrastructure.Repositories;

/***

    Part of infrastructure layer. It SHOULD not have presentation logic
    in most cases infrastructure don't depend on Application / Presentation layer.

    by: Kevin F. Macalalag
***/
public class TaskRepository(ApplicationDbContext context) : ITaskRepository
{
    private readonly ApplicationDbContext _context = context;

    public async Task CreateAsync(TaskItem task)
    {
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var task = await _context.Tasks.FindAsync(id);

        _context.Tasks.Remove(task!);
        await _context.SaveChangesAsync();
    }

    public async Task<List<TaskItem>> GetAllAsync()
    {

        var tasks = await _context.Tasks.ToListAsync();

        return tasks;
    }

    public async Task<TaskItem> GetByIdAsync(int id)
    {

        var task = await _context.Tasks.FindAsync(id);

        return task!;
    }

    public async Task UpdateAsync(int id, TaskItem updated)
    {
        var task = await _context.Tasks.FindAsync(id);

        task!.Title = updated.Title;
        task!.IsDone = updated.IsDone;

        await _context.SaveChangesAsync();

    }
}
