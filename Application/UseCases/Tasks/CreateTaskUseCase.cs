using System;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.UseCases.Tasks;

public class CreateTaskUseCase
{
    private readonly ITaskRepository _repository;

    public CreateTaskUseCase(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<TaskEntity> ExecuteAsync(string? title)
    {
        var task = new TaskEntity(title);
        
        await _repository.AddAsync(task);
        
        return task;
    }
}
