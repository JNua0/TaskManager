using System;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.UseCases.Tasks;

public class GetTaskByIDUseCase
{
    private readonly ITaskRepository _repository;

    public GetTaskByIDUseCase(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<TaskEntity> ExecuteAsync(Guid id)
    {
        var task = await _repository.GetByIdAsync(id);

        if (task == null)
            throw new InvalidOperationException($"No se encontró la Tarea con el ID: {id}");
        
        return task;
    }
}
