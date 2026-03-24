using System;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.UseCases.Tasks;

public class GetCompletedTasksUseCase
{
    private readonly ITaskRepository _repository;

    public GetCompletedTasksUseCase(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TaskEntity>> ExecuteAsync()
    {
        return await _repository.GetCompletedAsync();
    }
}
