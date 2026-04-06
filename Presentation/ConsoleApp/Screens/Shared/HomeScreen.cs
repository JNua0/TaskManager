using Spectre.Console;
using TaskManager.Presentation.ConsoleApp.Components.Common;
using TaskManager.Presentation.ConsoleApp.Interfaces;
using TaskManager.Presentation.ConsoleApp.Screens.Tasks;

namespace TaskManager.Presentation.ConsoleApp.Screens.Shared;

public class HomeScreen : IScreen
{
    private readonly ScreenManager _screenManager;

    public HomeScreen(ScreenManager screenManager)
    {
        _screenManager = screenManager;
    }

    public async Task ShowAsync()
    {
        RenderHeader();

        var menuOptions = new[]
        {
            "Crear una Tarea",
            "Ver Tareas pendientes",
            "Ver Tareas completadas",
            "Ver todas las Tareas",
            "Salir"
        };

        var menu = InputComponents.PromptMenu(" Menú", menuOptions);

        var optionSelected = AnsiConsole.Prompt(menu);
            
        switch (optionSelected)
        {
            case "Crear una Tarea":
                await _screenManager.ShowAsync<CreateTaskScreen>();
                break;

            case "Ver Tareas pendientes":
                await _screenManager.ShowAsync<IncompleteTasksScreen>();
                break;

            case "Ver Tareas completadas":
                await _screenManager.ShowAsync<CompletedTasksScreen>();
                break;
                
            case "Ver todas las Tareas":
                await _screenManager.ShowAsync<AllTasksScreen>();
                break;
                
            case "Salir":
                AnsiConsole.Clear();
                Environment.Exit(0);
                break;
            }
    }

    private void RenderHeader()
    {
        AnsiConsole.Clear();

        var panel = new Panel("[LightGoldenrod1 bold]Task Manager[/]")
            .HeavyBorder()
            .BorderColor(Color.LightGoldenrod1)
            .Padding(1,0);

        AnsiConsole.Write(panel);

        AnsiConsole.WriteLine();
    }
}
