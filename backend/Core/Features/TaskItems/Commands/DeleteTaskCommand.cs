using System;
using System.Windows.Input;
using Mediator;
using task_manager_api.Common;

namespace task_manager_api.Core.Features.TaskItems.Commands;

public record DeleteTaskCommand(int Id) : ICommand<Result> { }
