using task_manager_api.Core.Features.TaskItems.Queries;
using task_manager_api.Domain.Models;

namespace task_manager_api.Core.Contracts;

public interface ITaskRepository
{
    Task<List<TaskItem>> GetAllAsync();
    Task<TaskItem> GetByIdAsync(int id);
    Task CreateAsync(TaskItem task);
    Task UpdateAsync(int id, TaskItem updated);
    Task DeleteAsync(int id);
}
