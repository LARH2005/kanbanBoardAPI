using System.ComponentModel.DataAnnotations;

namespace KanbanBoard.Application.DTOs.Boards;

public class CreateBoardRequest
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}