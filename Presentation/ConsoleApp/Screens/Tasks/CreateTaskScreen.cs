using Spectre.Console;
using TaskManager.Application.Common.Utilities;
using TaskManager.Application.UseCases.Tasks;
using TaskManager.Domain.Entities;
using TaskManager.Presentation.ConsoleApp.Components.Common;
using TaskManager.Presentation.ConsoleApp.Interfaces;

namespace TaskManager.Presentation.ConsoleApp.Screens.Tasks;

public class CreateTaskScreen : IScreen
{
    private readonly CreateTaskUseCase _useCase;

    public CreateTaskScreen(CreateTaskUseCase useCase)
    {
        _useCase = useCase;
    }

    public async Task ShowAsync()
    {
        RenderHeader();

        while (true)
        {
            var title = AskTitle();

            if (title == null)
                return;

            var success = await TryCreateTask(title);

            if (success)
                return;
        }
    }

    private void RenderHeader()
    {
        AnsiConsole.Clear();

        AnsiConsole.Write(HeaderComponents.HeaderPagePanel("Crear nueva Tarea"));

        AnsiConsole.WriteLine(); 
        AnsiConsole.MarkupLine("Ingresa el [bold SpringGreen3]Titulo[/] o Presiona [bold IndianRed1]ESC[/] para cancelar.\n");
    }

    private string? AskTitle()
    {
        return InputComponents.AskWithEscape("[bold]  Titulo:[/]");
    }

    private void ShowSuccessMessage(TaskEntity task)
    {
        AnsiConsole.WriteLine();

        var rows = new Rows(
            new Markup($"[LightGoldenrod1 bold]       ID:[/] {task.Id}"),
            new Markup($"[LightGoldenrod1 bold]   Título:[/] [bold]{task.Title}[/]"),
            new Markup($"[LightGoldenrod1 bold]Creada el:[/] {task.CreatedAt.ToMexicoTime().ToString("dd/MM/yyyy HH:mm:ss")}")
        );

        AnsiConsole.Write(NotificationComponents.SuccessPanel(rows, "Tarea Creada con Exito"));

        AnsiConsole.WriteLine();

        AnsiConsole.Prompt(
            new TextPrompt<string>("\n[grey]Presiona [grey bold]Enter[/] para continuar...[/]")
                .AllowEmpty()
        );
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

    private async Task<bool> TryCreateTask(string title)
    {
        try
        {
            var task = await _useCase.ExecuteAsync(title);
            
            ShowSuccessMessage(task);

            return true;
        }
        catch (ArgumentNullException e)
        {
            ShowError(e.Message);
            return false;
        }
        catch (ArgumentException e)
        {
            ShowError(e.Message);
            return false;
        }
    }
}
