using System.ComponentModel.DataAnnotations;

namespace KanbanBoard.Application.DTOs.Cards;

public class CreateCardRequest
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }
}

public class UpdateCardRequest
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }
}

public class MoveCardRequest
{
    
    [Required]
    public Guid? ColumnId { get; set; }

    [Range(0, int.MaxValue)]
    public int Position { get; set; }
}