using System;
using task_manager_api.Core.Features.TaskItems.Queries;

namespace task_manager_api.Core.Features.Users.Queries;

public class UserDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public List<TaskItemDto> Tasks { get; set; } = [];

}
