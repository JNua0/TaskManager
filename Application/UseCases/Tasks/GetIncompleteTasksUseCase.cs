using System;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.UseCases.Tasks;

public class GetIncompleteTasksUseCase
{
    private readonly ITaskRepository _repository;

    public GetIncompleteTasksUseCase(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TaskEntity>> ExecuteAsync()
    {
        return await _repository.GetIncompleteAsync();
    }
}
