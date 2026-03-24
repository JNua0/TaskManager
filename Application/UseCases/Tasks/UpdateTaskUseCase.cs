using System;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.UseCases;

public class UpdateTaskUseCase
{
    private readonly ITaskRepository _repository;

    public UpdateTaskUseCase(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<TaskEntity> ExecuteAsync(Guid id, string newTitle)
    {
        var task = await _repository.GetByIdAsync(id);

        if (task == null)
            throw new KeyNotFoundException($"No se encontró la Tarea con el ID: {id}");

        task.UpdateTitle(newTitle);

        await _repository.UpdateAsync(task);
        await _repository.SaveChangesAsync();

        return task;
    }
}
