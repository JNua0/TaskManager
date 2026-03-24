using System;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.UseCases;

public class CompleteTaskUseCase
{
    private readonly ITaskRepository _repository;

    public CompleteTaskUseCase(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(Guid id)
    {
        var task = await _repository.GetByIdAsync(id);

        if (task == null)
            throw new KeyNotFoundException($"No se encontró la tarea con ID: {id}");

        task.MarkAsCompleted();
        await _repository.UpdateAsync(task);
        await _repository.SaveChangesAsync();
    }
}
