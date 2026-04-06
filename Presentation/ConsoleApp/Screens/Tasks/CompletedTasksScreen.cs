using System;
using Spectre.Console;
using TaskManager.Application.Common.Utilities;
using TaskManager.Application.UseCases.Tasks;
using TaskManager.Domain.Entities;
using TaskManager.Presentation.ConsoleApp.Components.Common;
using TaskManager.Presentation.ConsoleApp.Components.Tables;
using TaskManager.Presentation.ConsoleApp.Interfaces;

namespace TaskManager.Presentation.ConsoleApp.Screens.Tasks;

public class CompletedTasksScreen : IScreen
{
    private readonly GetCompletedTasksUseCase _getCompletedTasksUseCase;
    private readonly DeleteTaskUseCase _deleteTaskUseCase;
    private readonly DeleteCompletedTasksUseCase _deleteCompletedTasksUseCase;

    public CompletedTasksScreen(
        GetCompletedTasksUseCase getCompletedTasksUseCase,
        DeleteTaskUseCase deleteTaskUseCase,
        DeleteCompletedTasksUseCase deleteCompletedTasksUseCase
    )
    {
        _getCompletedTasksUseCase = getCompletedTasksUseCase;
        _deleteTaskUseCase = deleteTaskUseCase;
        _deleteCompletedTasksUseCase = deleteCompletedTasksUseCase;
    }

    public async Task ShowAsync()
    {
        while (true)
        {
            RenderHeader();

            var tasks = await _getCompletedTasksUseCase.ExecuteAsync();

            RenderTable(tasks);

            string[] options = !tasks.Any() ? new[] {"Volver"} : new[] {"Eliminar Tarea", "Eliminar todas las Tareas", "Volver"};

            var menu = InputComponents.PromptMenu("Menú", options);

            var optionSelected = AnsiConsole.Prompt(menu);

            if (optionSelected == "Volver")
                return;

            await HandleOption(optionSelected);
        }
    }

    private void RenderHeader()
    {
        AnsiConsole.Clear();
        AnsiConsole.Write(HeaderComponents.HeaderPagePanel("Tareas completadas"));
    }

    private void RenderTable(IEnumerable<TaskEntity> tasks)
    {
        AnsiConsole.Write(AllTasksTable.Build(tasks));
        AnsiConsole.Markup("\n");
    }

    private async Task HandleOption(string option)
    {
        switch (option)
        {
            case "Eliminar Tarea":
                await DeleteTaskFlow();
                break;

            case "Eliminar todas las Tareas":
                await DeleteAllTask();
                break;
        }
    }

    private async Task DeleteTaskFlow()
    {
        AnsiConsole.Clear();

        var tasks = await _getCompletedTasksUseCase.ExecuteAsync();

        var task = AnsiConsole.Prompt(InputComponents.TasksMenu(tasks));

        AnsiConsole.Write(NotificationComponents.TaskSelectedPanel(
            new Rows(
                new Markup($"[Gray70 bold]       ID:[/] [bold Khaki1]{task.Id}[/]"),
                new Markup($"[Gray70 bold]   Título:[/] [LightSlateBlue]{task.Title}[/]"),
                new Markup($"[Gray70 bold]Creada el:[/] {task.CreatedAt.ToMexicoTime().ToString("dd/MM/yyyy HH:mm:ss")}")
            )
        ));

        if (AnsiConsole.Confirm("¿Deseas completar la Tarea?"))
            await _deleteTaskUseCase.ExecuteAsync(task.Id);
    }

    private async Task DeleteAllTask()
    {
        AnsiConsole.Write(NotificationComponents.WarningPanel(
            new Rows(
                new Markup($"[LightGoldenrod1]Vas a eliminar [red]TODAS[/] las Tareas que ya se han completado.[/]")
            ),
            "Advertencia"
        ));

        if (AnsiConsole.Confirm("¿Deseas continuar?"))
            await _deleteCompletedTasksUseCase.ExecuteAsync();
    }
}
