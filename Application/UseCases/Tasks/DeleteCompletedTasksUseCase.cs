using System;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.UseCases.Tasks;

public class DeleteCompletedTasksUseCase
{
    private readonly ITaskRepository _repository;

    public DeleteCompletedTasksUseCase(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync()
    {
        await _repository.DeleteCompletedAsync();
    }
}
