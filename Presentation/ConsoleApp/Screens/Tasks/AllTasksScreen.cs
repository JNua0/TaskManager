using System;
using Spectre.Console;
using TaskManager.Application.UseCases.Tasks;
using TaskManager.Domain.Entities;
using TaskManager.Presentation.ConsoleApp.Components.Common;
using TaskManager.Presentation.ConsoleApp.Components.Tables;
using TaskManager.Presentation.ConsoleApp.Interfaces;

namespace TaskManager.Presentation.ConsoleApp.Screens.Tasks;

public class AllTasksScreen : IScreen
{
    private readonly GetAllTasksUseCase _getAllTasksUseCase;

    public AllTasksScreen(GetAllTasksUseCase getAllTasksUseCase)
    {
        _getAllTasksUseCase = getAllTasksUseCase;
    }

    public async Task ShowAsync()
    {
        while (true)
        {
            RenderHeader();

            var tasks = await _getAllTasksUseCase.ExecuteAsync();

            RenderTable(tasks);

            string[] options = new[] {"Volver"};

            // string[] options = !tasks.Any() ? new[] {"Volver"} : new[] {"Eliminar Tarea", "Eliminar todas las Tareas", "Volver"};

            var menu = InputComponents.PromptMenu("Menú", options);

            var optionSelected = AnsiConsole.Prompt(menu);

            if (optionSelected == "Volver")
                return;
        }
    }

    private void RenderHeader()
    {
        AnsiConsole.Clear();
        AnsiConsole.Write(HeaderComponents.HeaderPagePanel("Tareas pendientes"));
    }

    private void RenderTable(IEnumerable<TaskEntity> tasks)
    {
        AnsiConsole.Write(AllTasksTable.Build(tasks));
        AnsiConsole.Markup("\n");
    }
}
