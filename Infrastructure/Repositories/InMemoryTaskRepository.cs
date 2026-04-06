using System;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Infrastructure.Repositories;

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<TaskEntity> _tasks = new();

    public Task<IEnumerable<TaskEntity>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<TaskEntity>>(_tasks);
    }

    public Task<TaskEntity?> GetByIdAsync(Guid id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);

        return Task.FromResult(task);
    }

    public Task<IEnumerable<TaskEntity>> GetCompletedAsync()
    {
        var completedTasks = _tasks.Where(t => t.Completed);

        return Task.FromResult(completedTasks);
    }

    public Task<IEnumerable<TaskEntity>> GetIncompleteAsync()
    {
        var incompleteTasks = _tasks.Where(t => !t.Completed);

        return Task.FromResult(incompleteTasks);
    }

    public Task AddAsync(TaskEntity task)
    {
        _tasks.Add(task);

        return Task.CompletedTask;
    }

    public Task UpdateAsync(TaskEntity task)
    {
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id)
    {
        var removed = _tasks.RemoveAll(t => t.Id == id);
    
        if (removed == 0)
            throw new KeyNotFoundException("Tarea no encontrada.");
    
        return Task.CompletedTask;
    }

    public Task DeleteCompletedAsync()
    {
        _tasks.RemoveAll(t => t.Completed);
        return Task.CompletedTask;
    }
}
