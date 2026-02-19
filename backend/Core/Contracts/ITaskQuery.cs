using System;
using task_manager_api.Core.Features.TaskItems.Queries;

namespace task_manager_api.Core.Contracts;

public interface ITaskQuery
{
    Task<List<TaskItemDto>> GetAll();
    Task<TaskItemDto> GetById(int id);

}
