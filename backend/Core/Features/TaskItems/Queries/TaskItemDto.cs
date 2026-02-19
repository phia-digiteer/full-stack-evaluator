using System;

namespace task_manager_api.Core.Features.TaskItems.Queries;

public class TaskItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsDone { get; set; }
    public int UserId { get; set; }
}
