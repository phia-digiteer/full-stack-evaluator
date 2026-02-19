using System;
using Microsoft.EntityFrameworkCore;
using task_manager_api.Common.helpers;
using task_manager_api.Core.Contracts;
using task_manager_api.Core.Features.Users.Queries;
using task_manager_api.Infrastructure.Data;

namespace task_manager_api.Infrastructure.Services;

public class CustomLoginService(ApplicationDbContext context) : ICustomLoginService
{
    private readonly ApplicationDbContext _context = context;

    public async Task<UserDto> Login(string email, string password)
    {

        var result = await _context.Users
            .Where(p => p.Email == email && p.PasswordHash == password)
            .Select(p => new UserDto
            {
                Id = p.Id,
                Email = p.Email
            }).SingleOrDefaultAsync();


        return result!;
    }


}
