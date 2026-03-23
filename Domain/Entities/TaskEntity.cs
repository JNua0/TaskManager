using System;

namespace TaskManager.Domain.Entities;

public class TaskEntity
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public bool Completed { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; } = null;

    public TaskEntity(string title)
    {
        Title = ValidateTitle(title);
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkAsCompleted()
    {
        if (Completed)
            throw new InvalidOperationException("La Tarea ya se ha completado.");
        
        Completed = true;
        CompletedAt = DateTime.UtcNow;
    }

    public void UpdateTitle(string newTitle)
    {
        if (Completed)
            throw new InvalidOperationException("No se puede modificar una Tarea completada.");

        Title = ValidateTitle(newTitle);
    }

    private string ValidateTitle(string? title)
    {
        if (title is null)
            throw new ArgumentNullException(nameof(title), "El Título no puede ser null.");

        var cleanTitle = title.Trim();

        if (string.IsNullOrWhiteSpace(cleanTitle))
            throw new ArgumentException("El Título no puede estar vacío.", nameof(title));

        if (cleanTitle.Length < 5)
            throw new ArgumentException("El Título debe tener al menos 5 caracteres.", nameof(title));

        if (cleanTitle.Length > 50)
            throw new ArgumentException("El Título no puede exceder 50 caracteres.", nameof(title));

        return cleanTitle;
    }
}
