namespace KanbanBoard.Application.DTOs.Boards;

public record CardResponse(Guid Id, string Title, string? Description, int Position);
public record ColumnResponse(Guid Id, string Name, int Position, List<CardResponse> Cards);
public record BoardSummaryResponse(Guid Id, string Name, DateTime CreatedAt);
public record BoardDetailResponse(Guid Id, string Name, DateTime CreatedAt, List<ColumnResponse> Columns);