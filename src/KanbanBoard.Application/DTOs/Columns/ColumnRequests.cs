using System.ComponentModel.DataAnnotations;

namespace KanbanBoard.Application.DTOs.Columns;

public class CreateColumnRequest
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}

public class RenameColumnRequest
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}

public class MoveColumnRequest
{
    [Range(0, int.MaxValue)]
    public int Position { get; set; }
}