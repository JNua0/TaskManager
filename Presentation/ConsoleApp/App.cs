using TaskManager.Presentation.ConsoleApp.Screens;
using TaskManager.Presentation.ConsoleApp.Screens.Shared;

namespace TaskManager.Presentation.ConsoleApp;

public class App
{
    private readonly ScreenManager _screenManager;

    public App(ScreenManager screenManager)
    {
        _screenManager = screenManager;
    }

    public async Task Run()
    {
        while (true)
        {
            await _screenManager.ShowAsync<HomeScreen>();
        }
    }
}
