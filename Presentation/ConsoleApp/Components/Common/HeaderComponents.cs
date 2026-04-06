using System;
using Spectre.Console;

namespace TaskManager.Presentation.ConsoleApp.Components.Common;

public static class HeaderComponents
{
    public static Panel HeaderPagePanel(string title)
    {
        return new Panel($"[deepskyblue1]{title}[/]")
            .BorderColor(Color.Gray46)
            .Padding(1,0);
    }
}
