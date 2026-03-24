using System;
using TaskManager.Domain.Entities;

namespace TaskManager.Domain.Interfaces;

public interface ITaskRepository
{
    Task<IEnumerable<TaskEntity>> GetAllAsync();
    Task<TaskEntity?> GetByIdAsync(Guid id);
    Task AddAsync(TaskEntity task);
    Task UpdateAsync(TaskEntity task);
    Task SaveChangesAsync();
}
