using System;
using Microsoft.EntityFrameworkCore;
using task_manager_api.Core.Contracts;
using task_manager_api.Core.Features.TaskItems.Queries;
using task_manager_api.Core.Features.Users.Queries;
using task_manager_api.Domain.Models;
using task_manager_api.Infrastructure.Data;

namespace task_manager_api.Infrastructure.Repositories;

public class UserRepository(ApplicationDbContext context) : IUserRepository
{
    private readonly ApplicationDbContext _context = context;

    public async Task CreateAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(User user)
    {
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
    }

    public async Task<User> GetById(int id)
    {
        var user = await _context.Users
            .Include(p => p.Tasks)
            .SingleOrDefaultAsync(p => p.Id == id);

        return user!;
    }

    public async Task UpdateAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }
}
