using Microsoft.EntityFrameworkCore;
using Moq;
using task_manager_api.Domain.Models;
using task_manager_api.Infrastructure.Data;
using task_manager_api.Infrastructure.Repositories;
using Xunit;

namespace task_manager_api.Tests.Repositories;

public class TaskRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly TaskRepository _taskRepository;

    public TaskRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _taskRepository = new TaskRepository(_context);
    }

    #region CreateAsync Tests

    [Fact]
    public async Task CreateAsync_WithValidTask_ShouldAddTaskToDatabase()
    {
        // Arrange
        var task = new TaskItem
        {
            Id = 1,
            Title = "Test Task",
            IsDone = false,
            UserId = 1
        };

        // Act
        await _taskRepository.CreateAsync(task);

        // Assert
        var createdTask = await _context.Tasks.FindAsync(1);
        Assert.NotNull(createdTask);
        Assert.Equal("Test Task", createdTask.Title);
        Assert.False(createdTask.IsDone);
        Assert.Equal(1, createdTask.UserId);
    }

    [Fact]
    public async Task CreateAsync_WithMultipleTasks_ShouldAddAllTasks()
    {
        // Arrange
        var task1 = new TaskItem { Id = 1, Title = "Task 1", IsDone = false, UserId = 1 };
        var task2 = new TaskItem { Id = 2, Title = "Task 2", IsDone = false, UserId = 1 };

        // Act
        await _taskRepository.CreateAsync(task1);
        await _taskRepository.CreateAsync(task2);

        // Assert
        var allTasks = await _context.Tasks.ToListAsync();
        Assert.Equal(2, allTasks.Count);
        Assert.Contains(allTasks, t => t.Title == "Task 1");
        Assert.Contains(allTasks, t => t.Title == "Task 2");
    }

    [Fact]
    public async Task CreateAsync_WithCompletedTask_ShouldPreserveIsDoneStatus()
    {
        // Arrange
        var task = new TaskItem
        {
            Id = 1,
            Title = "Completed Task",
            IsDone = true,
            UserId = 1
        };

        // Act
        await _taskRepository.CreateAsync(task);

        // Assert
        var createdTask = await _context.Tasks.FindAsync(1);
        Assert.NotNull(createdTask);
        Assert.True(createdTask.IsDone);
    }

    #endregion

    #region GetByIdAsync Tests

    [Fact]
    public async Task GetByIdAsync_WithExistingId_ShouldReturnTask()
    {
        // Arrange
        var task = new TaskItem { Id = 1, Title = "Get by ID Task", IsDone = false, UserId = 1 };
        await _taskRepository.CreateAsync(task);

        // Act
        var retrievedTask = await _taskRepository.GetByIdAsync(1);

        // Assert
        Assert.NotNull(retrievedTask);
        Assert.Equal(1, retrievedTask.Id);
        Assert.Equal("Get by ID Task", retrievedTask.Title);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistingId_ShouldReturnNull()
    {
        // Act
        var retrievedTask = await _taskRepository.GetByIdAsync(999);

        // Assert
        Assert.Null(retrievedTask);
    }

    [Fact]
    public async Task GetByIdAsync_WithSpecificId_ShouldReturnCorrectTask()
    {
        // Arrange
        var task1 = new TaskItem { Id = 1, Title = "Task 1", IsDone = false, UserId = 1 };
        var task2 = new TaskItem { Id = 2, Title = "Task 2", IsDone = true, UserId = 1 };
        await _taskRepository.CreateAsync(task1);
        await _taskRepository.CreateAsync(task2);

        // Act
        var retrievedTask = await _taskRepository.GetByIdAsync(2);

        // Assert
        Assert.NotNull(retrievedTask);
        Assert.Equal(2, retrievedTask.Id);
        Assert.Equal("Task 2", retrievedTask.Title);
        Assert.True(retrievedTask.IsDone);
    }

    #endregion

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_WithNoTasks_ShouldReturnEmptyList()
    {
        // Act
        var tasks = await _taskRepository.GetAllAsync();

        // Assert
        Assert.NotNull(tasks);
        Assert.Empty(tasks);
    }

    [Fact]
    public async Task GetAllAsync_WithMultipleTasks_ShouldReturnAllTasks()
    {
        // Arrange
        var task1 = new TaskItem { Id = 1, Title = "Task 1", IsDone = false, UserId = 1 };
        var task2 = new TaskItem { Id = 2, Title = "Task 2", IsDone = false, UserId = 1 };
        var task3 = new TaskItem { Id = 3, Title = "Task 3", IsDone = true, UserId = 2 };

        await _taskRepository.CreateAsync(task1);
        await _taskRepository.CreateAsync(task2);
        await _taskRepository.CreateAsync(task3);

        // Act
        var allTasks = await _taskRepository.GetAllAsync();

        // Assert
        Assert.NotNull(allTasks);
        Assert.Equal(3, allTasks.Count);
        Assert.Contains(allTasks, t => t.Title == "Task 1");
        Assert.Contains(allTasks, t => t.Title == "Task 2");
        Assert.Contains(allTasks, t => t.Title == "Task 3");
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnTasksWithCorrectProperties()
    {
        // Arrange
        var task = new TaskItem { Id = 1, Title = "Detailed Task", IsDone = true, UserId = 5 };
        await _taskRepository.CreateAsync(task);

        // Act
        var allTasks = await _taskRepository.GetAllAsync();

        // Assert
        Assert.Single(allTasks);
        var retrievedTask = allTasks[0];
        Assert.Equal(1, retrievedTask.Id);
        Assert.Equal("Detailed Task", retrievedTask.Title);
        Assert.True(retrievedTask.IsDone);
        Assert.Equal(5, retrievedTask.UserId);
    }

    [Fact]
    public async Task GetAllAsync_WithMixedCompletionStatuses_ShouldReturnAll()
    {
        // Arrange
        var pendingTask = new TaskItem { Id = 1, Title = "Pending", IsDone = false, UserId = 1 };
        var completedTask = new TaskItem { Id = 2, Title = "Completed", IsDone = true, UserId = 1 };

        await _taskRepository.CreateAsync(pendingTask);
        await _taskRepository.CreateAsync(completedTask);

        // Act
        var allTasks = await _taskRepository.GetAllAsync();

        // Assert
        Assert.Equal(2, allTasks.Count);
        Assert.Single(allTasks.Where(t => t.IsDone));
        Assert.Single(allTasks.Where(t => !t.IsDone));
    }

    #endregion

    #region UpdateAsync Tests

    [Fact]
    public async Task UpdateAsync_WithValidData_ShouldUpdateTaskTitle()
    {
        // Arrange
        var originalTask = new TaskItem { Id = 1, Title = "Original Title", IsDone = false, UserId = 1 };
        await _taskRepository.CreateAsync(originalTask);

        var updatedTask = new TaskItem { Id = 1, Title = "Updated Title", IsDone = false, UserId = 1 };

        // Act
        await _taskRepository.UpdateAsync(1, updatedTask);

        // Assert
        var result = await _context.Tasks.FindAsync(1);
        Assert.NotNull(result);
        Assert.Equal("Updated Title", result.Title);
    }

    [Fact]
    public async Task UpdateAsync_WithValidData_ShouldUpdateTaskStatus()
    {
        // Arrange
        var originalTask = new TaskItem { Id = 1, Title = "Task", IsDone = false, UserId = 1 };
        await _taskRepository.CreateAsync(originalTask);

        var updatedTask = new TaskItem { Id = 1, Title = "Task", IsDone = true, UserId = 1 };

        // Act
        await _taskRepository.UpdateAsync(1, updatedTask);

        // Assert
        var result = await _context.Tasks.FindAsync(1);
        Assert.NotNull(result);
        Assert.True(result.IsDone);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateBothTitleAndStatus()
    {
        // Arrange
        var originalTask = new TaskItem { Id = 1, Title = "Original", IsDone = false, UserId = 1 };
        await _taskRepository.CreateAsync(originalTask);

        var updatedTask = new TaskItem { Id = 1, Title = "Modified", IsDone = true, UserId = 1 };

        // Act
        await _taskRepository.UpdateAsync(1, updatedTask);

        // Assert
        var result = await _context.Tasks.FindAsync(1);
        Assert.NotNull(result);
        Assert.Equal("Modified", result.Title);
        Assert.True(result.IsDone);
    }

    [Fact]
    public async Task UpdateAsync_ShouldNotAffectOtherTasks()
    {
        // Arrange
        var task1 = new TaskItem { Id = 1, Title = "Task 1", IsDone = false, UserId = 1 };
        var task2 = new TaskItem { Id = 2, Title = "Task 2", IsDone = false, UserId = 1 };

        await _taskRepository.CreateAsync(task1);
        await _taskRepository.CreateAsync(task2);

        var updatedTask = new TaskItem { Id = 1, Title = "Updated Task 1", IsDone = true, UserId = 1 };

        // Act
        await _taskRepository.UpdateAsync(1, updatedTask);

        // Assert
        var result1 = await _context.Tasks.FindAsync(1);
        var result2 = await _context.Tasks.FindAsync(2);

        Assert.Equal("Updated Task 1", result1!.Title);
        Assert.Equal("Task 2", result2!.Title);
        Assert.False(result2.IsDone);
    }

    [Fact]
    public async Task UpdateAsync_WithEmptyTitle_ShouldUpdateToEmptyTitle()
    {
        // Arrange
        var originalTask = new TaskItem { Id = 1, Title = "Original", IsDone = false, UserId = 1 };
        await _taskRepository.CreateAsync(originalTask);

        var updatedTask = new TaskItem { Id = 1, Title = string.Empty, IsDone = false, UserId = 1 };

        // Act
        await _taskRepository.UpdateAsync(1, updatedTask);

        // Assert
        var result = await _context.Tasks.FindAsync(1);
        Assert.NotNull(result);
        Assert.Equal(string.Empty, result.Title);
    }

    #endregion

    #region DeleteAsync Tests

    [Fact]
    public async Task DeleteAsync_WithExistingTask_ShouldRemoveFromDatabase()
    {
        // Arrange
        var task = new TaskItem { Id = 1, Title = "Task to Delete", IsDone = false, UserId = 1 };
        await _taskRepository.CreateAsync(task);

        // Act
        await _taskRepository.DeleteAsync(1);

        // Assert
        var deletedTask = await _context.Tasks.FindAsync(1);
        Assert.Null(deletedTask);
    }

    [Fact]
    public async Task DeleteAsync_ShouldOnlyRemoveTargetTask()
    {
        // Arrange
        var task1 = new TaskItem { Id = 1, Title = "Task 1", IsDone = false, UserId = 1 };
        var task2 = new TaskItem { Id = 2, Title = "Task 2", IsDone = false, UserId = 1 };

        await _taskRepository.CreateAsync(task1);
        await _taskRepository.CreateAsync(task2);

        // Act
        await _taskRepository.DeleteAsync(1);

        // Assert
        var allTasks = await _context.Tasks.ToListAsync();
        Assert.Single(allTasks);
        Assert.Equal(2, allTasks[0].Id);
    }

    [Fact]
    public async Task DeleteAsync_WithMultipleDeletions_ShouldRemoveAllTargeted()
    {
        // Arrange
        var task1 = new TaskItem { Id = 1, Title = "Task 1", IsDone = false, UserId = 1 };
        var task2 = new TaskItem { Id = 2, Title = "Task 2", IsDone = false, UserId = 1 };
        var task3 = new TaskItem { Id = 3, Title = "Task 3", IsDone = false, UserId = 1 };

        await _taskRepository.CreateAsync(task1);
        await _taskRepository.CreateAsync(task2);
        await _taskRepository.CreateAsync(task3);

        // Act
        await _taskRepository.DeleteAsync(1);
        await _taskRepository.DeleteAsync(3);

        // Assert
        var allTasks = await _context.Tasks.ToListAsync();
        Assert.Single(allTasks);
        Assert.Equal(2, allTasks[0].Id);
    }

    [Fact]
    public async Task DeleteAsync_WithNonExistingId_ShouldThrowException()
    {
        // Act & Assert - Should throw ArgumentNullException due to repository behavior
        // This test documents that the repository throws when trying to delete a non-existent task
        // In a production scenario, this could be improved to handle gracefully
        await Assert.ThrowsAsync<ArgumentNullException>(() => _taskRepository.DeleteAsync(999));
    }

    #endregion

    void IDisposable.Dispose()
    {
        _context.Dispose();
    }
}
