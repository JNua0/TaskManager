using System;
using Microsoft.Extensions.DependencyInjection;
using TaskManager.Presentation.ConsoleApp.Interfaces;

namespace TaskManager.Presentation.ConsoleApp.Screens;

public class ScreenManager
{
    private readonly IServiceProvider _provider;

    public ScreenManager(IServiceProvider provider)
    {
        _provider = provider;
    }

    public async Task ShowAsync<T>() where T : IScreen
    {
        var screen = _provider.GetRequiredService<T>();
        await screen.ShowAsync();
    }
}
