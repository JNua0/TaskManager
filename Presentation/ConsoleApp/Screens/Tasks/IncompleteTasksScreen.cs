using Spectre.Console;
using TaskManager.Application.Common.Utilities;
using TaskManager.Application.UseCases.Tasks;
using TaskManager.Domain.Entities;
using TaskManager.Presentation.ConsoleApp.Components.Common;
using TaskManager.Presentation.ConsoleApp.Components.Tables;
using TaskManager.Presentation.ConsoleApp.Interfaces;

namespace TaskManager.Presentation.ConsoleApp.Screens.Tasks;

public class IncompleteTasksScreen : IScreen
{
    private readonly GetIncompleteTasksUseCase _getIncompleteTasksUseCase;
    private readonly CompleteTaskUseCase _completeTaskUseCase;
    private readonly UpdateTaskUseCase _updateTaskUseCase;

    public IncompleteTasksScreen(
        GetIncompleteTasksUseCase getIncompleteTasksUseCase,
        CompleteTaskUseCase completeTaskUseCase,
        UpdateTaskUseCase updateTaskUseCase
        )
    {
        _getIncompleteTasksUseCase = getIncompleteTasksUseCase;
        _completeTaskUseCase = completeTaskUseCase;
        _updateTaskUseCase = updateTaskUseCase;
    }

    public async Task ShowAsync()
    {
        while (true)
        {
            RenderHeader();

            var tasks = await _getIncompleteTasksUseCase.ExecuteAsync();
            
            string[] options = !tasks.Any() ? new[] {"Volver"} : new[] {"Completar Tarea", "Editar título", "Volver"};

            RenderTable(tasks);
            
            var menu = InputComponents.PromptMenu("Menú", options);

            var optionSelected = AnsiConsole.Prompt(menu);

            if (optionSelected == "Volver")
                return;

            await HandleOption(optionSelected);
        }
    }

    private async Task HandleOption(string option)
    {
        switch (option)
        {
            case "Completar Tarea":
                await CompleteTaskFlow();
                break;

            case "Editar título":
                await UpdateTaskFlow();
                break;
        }
    }

    private void RenderHeader()
    {
        AnsiConsole.Clear();
        AnsiConsole.Write(HeaderComponents.HeaderPagePanel("Tareas pendientes"));
    }

    private void RenderTable(IEnumerable<TaskEntity> tasks)
    {
        AnsiConsole.Write(AllTasksTable.Build(tasks, "No hay Tareas pendientes"));
        AnsiConsole.Markup("\n");
    }

    private async Task CompleteTaskFlow()
    {
        AnsiConsole.Clear();

        var tasks = await _getIncompleteTasksUseCase.ExecuteAsync();

        var task = AnsiConsole.Prompt(InputComponents.TasksMenu(tasks));

        AnsiConsole.Write(NotificationComponents.TaskSelectedPanel(
            new Rows(
                new Markup($"[Gray70 bold]       ID:[/] [bold Khaki1]{task.Id}[/]"),
                new Markup($"[Gray70 bold]   Título:[/] [LightSlateBlue]{task.Title}[/]"),
                new Markup($"[Gray70 bold]Creada el:[/] {task.CreatedAt.ToMexicoTime().ToString("dd/MM/yyyy HH:mm:ss")}")
            )
        ));

        if (AnsiConsole.Confirm("¿Deseas completar la Tarea?"))
            await _completeTaskUseCase.ExecuteAsync(task.Id);
        
    }

    public async Task UpdateTaskFlow()
    {
        AnsiConsole.Clear();

        var tasks = await _getIncompleteTasksUseCase.ExecuteAsync();

        var task = AnsiConsole.Prompt(InputComponents.TasksMenu(tasks));

        AnsiConsole.Write(NotificationComponents.TaskSelectedPanel(
            new Rows(
                new Markup($"[Gray70 bold]       ID:[/] [bold Khaki1]{task.Id}[/]"),
                new Markup($"[Gray70 bold]   Título:[/] [LightSlateBlue]{task.Title}[/]"),
                new Markup($"[Gray70 bold]Creada el:[/] {task.CreatedAt.ToMexicoTime().ToString("dd/MM/yyyy HH:mm:ss")}")
            )
        ));

        if (AnsiConsole.Confirm("¿Deseas editar la Tarea?"))
        {
            AnsiConsole.WriteLine();

            while (true)
            {
                try
                {
                    var title = AnsiConsole.Ask<string>("Nuevo título:");

                    await _updateTaskUseCase.ExecuteAsync(task.Id, title);

                    AnsiConsole.WriteLine();

                    var rows = new Rows(
                        new Markup($"[LightGoldenrod1 bold]       ID:[/] {task.Id}"),
                        new Markup($"[LightGoldenrod1 bold]   Título:[/] [bold]{task.Title}[/]"),
                        new Markup($"[LightGoldenrod1 bold]Creada el:[/] {task.CreatedAt.ToMexicoTime().ToString("dd/MM/yyyy HH:mm:ss")}")
                    );

                    AnsiConsole.Write(NotificationComponents.SuccessPanel(rows, "Tarea editada con exito"));

                    AnsiConsole.WriteLine();

                    AnsiConsole.Prompt(
                        new TextPrompt<string>("\n[grey]Presiona [grey bold]Enter[/] para continuar...[/]")
                            .AllowEmpty()
                    );

                    return;
                }
                catch (ArgumentNullException e)
                {
                    ShowError(e.Message);
                }
                catch (ArgumentException e)
                {
                    ShowError(e.Message);
                }
            }
        }
    }

    private void ShowError(string message)
    {
        AnsiConsole.WriteLine();

        AnsiConsole.Write(NotificationComponents.ErrorPanel(
            new Rows(
                new Markup($"{message}")
            ),
            "Error!"
        ));

        AnsiConsole.WriteLine();
    }
}
