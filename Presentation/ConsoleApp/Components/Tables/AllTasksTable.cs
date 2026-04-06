using Spectre.Console;
using TaskManager.Application.Common.Utilities;
using TaskManager.Domain.Entities;

namespace TaskManager.Presentation.ConsoleApp.Components.Tables;

public static class AllTasksTable
{
    public static Table Build(IEnumerable<TaskEntity> tasks, string messageEmpty = "No hay Tareas")
    {
        var table = new Table().RoundedBorder().BorderColor(Color.Silver);

        table.AddColumn("[khaki1 bold]ID[/]", col => col.Centered());
        table.AddColumn("[LightSlateBlue bold]Titulo[/]", col => col.Centered());
        table.AddColumn("[bold]Creada el[/]", col => col.Centered());
        table.AddColumn("[bold]Terminada el[/]", col => col.Centered());
        table.AddColumn("[bold]Estatus[/]", col => col.Centered());

        if (!tasks.Any())
        {
            table.AddRow(
                $"[DarkOrange]{messageEmpty}[/]",
                "---",
                "---",
                "---",
                "---"
            );

            return table;
        }

        foreach (var task in tasks)
        {
            table.AddRow(
                $"[khaki1]{task.Id.ToString()}[/]",
                $"[LightSlateBlue]{task.Title}[/]",
                task.CreatedAt.ToMexicoTime().ToString("dd/MM/yyyy HH:mm:ss"),
                task.CompletedAt.HasValue ? task.CompletedAt.Value.ToMexicoTime().ToString("dd/MM/yyyy HH:mm:ss") : "----",
                task.Completed ? "[green]Completada[/]" : "[red]Pendiente[/]"
            );
        }

        return table;
    }
}
