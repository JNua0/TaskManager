using System;
using Spectre.Console;
using TaskManager.Application.Common.Utilities;
using TaskManager.Domain.Entities;

namespace TaskManager.Presentation.ConsoleApp.Components.Common;

public static class NotificationComponents
{
    public static Panel SuccessPanel(Rows rows, string header)
    {
        var panel = new Panel(
            rows
        )
        .Header($"[SpringGreen2_1 bold]{header}[/]")
        .Border(BoxBorder.Rounded)
        .BorderColor(Color.SpringGreen2_1)
        .Padding(2,1);

        return panel;
    }

    public static Panel ErrorPanel(Rows rows, string header)
    {
        var panel = new Panel(
            rows
        )
        .Header($"[IndianRed1 bold]{header}[/]")
        .BorderColor(Color.IndianRed1)
        .Padding(2,1);

        return panel;
    }

    public static Panel WarningPanel(Rows rows, string header)
    {
        var panel = new Panel(
            rows
        )
        .Header($"[LightGoldenrod1 bold]{header}[/]")
        .BorderColor(Color.LightGoldenrod1)
        .Padding(2,1);

        return panel;
    }

    public static Panel TaskSelectedPanel(Rows rows)
    {
        return new Panel(rows)
            .Header("[bold LightGoldenrod1]Tarea seleccionada:[/]")
            .Padding(2,1)
            .BorderColor(Color.Gray70);
    }
}
