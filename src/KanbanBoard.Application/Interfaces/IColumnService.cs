using KanbanBoard.Application.DTOs.Columns;

namespace KanbanBoard.Application.Interfaces;

public interface IColumnService
{
    Task<ColumnSummaryResponse> CreateAsync(Guid userId, Guid boardId, CreateColumnRequest request, CancellationToken ct = default);
    Task<ColumnSummaryResponse> RenameAsync(Guid userId, Guid boardId, Guid columnId, RenameColumnRequest request, CancellationToken ct = default);
    Task<List<ColumnSummaryResponse>> MoveAsync(Guid userId, Guid boardId, Guid columnId, MoveColumnRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid userId, Guid boardId, Guid columnId, CancellationToken ct = default);
}