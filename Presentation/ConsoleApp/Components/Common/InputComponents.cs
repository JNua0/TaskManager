using System.Text;
using Spectre.Console;
using TaskManager.Application.Common.Utilities;
using TaskManager.Domain.Entities;

namespace TaskManager.Presentation.ConsoleApp.Components.Common;

public static class InputComponents
{
    public static string? AskWithEscape(string message)
    {
        AnsiConsole.Markup($"{message} ");  // imprime el mensaje del input

        var input = new StringBuilder();    // creador de strings

        while (true)    // bucle infinito
        {
            var key = Console.ReadKey(intercept: true);     // lee una tecla

            if (key.Key == ConsoleKey.Escape)               // si es la tecla ESC
            {
                AnsiConsole.MarkupLine("\n[red]Entrada cancelada[/]");
                return null;
            }

            if (key.Key == ConsoleKey.Enter)                // si es Enter
            {
                Console.WriteLine();
                return input.ToString();
            }

            if (key.Key == ConsoleKey.Backspace && input.Length > 0)    // si es Backspace (borrar)
            {
                input.Length--;
                Console.Write("\b \b");
                continue;
            }

            input.Append(key.KeyChar);  // guardar caracter presionado y pintar en pantalla
            Console.Write(key.KeyChar);
        }
    }

    public static SelectionPrompt<string> PromptMenu(string title, string[] options)
    {
        return new SelectionPrompt<string>()
            .Title($"[bold]{title}[/]")
            .AddChoices(options)
            .WrapAround()
            .HighlightStyle(new Style(Color.SpringGreen2_1, null, Decoration.Bold | Decoration.Underline));
    }

    public static SelectionPrompt<TaskEntity> TasksMenu(IEnumerable<TaskEntity> tasks)
    {
        return new SelectionPrompt<TaskEntity>()
            .Title("[bold]Selecciona la Tarea:[/]")
            .UseConverter(t => $"[LightSlateBlue]{t.Title}[/] [Silver]({t.CreatedAt.ToMexicoTime():dd/MM/yyyy HH:mm})[/] ID: [khaki1]{t.Id}[/]")
            .AddChoices(tasks)
            .WrapAround()
            .HighlightStyle(new Style(Color.MediumPurple1, null, Decoration.Bold | Decoration.Underline));
    }
}

