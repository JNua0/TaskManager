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
        var compleredTasks = await _repository.GetCompletedAsync();

        foreach (var task in compleredTasks)
            await _repository.DeleteAsync(task.Id);
    }
}
