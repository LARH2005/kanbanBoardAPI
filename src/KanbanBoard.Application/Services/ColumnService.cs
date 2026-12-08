using KanbanBoard.Application.DTOs.Columns;
using KanbanBoard.Application.Exceptions;
using KanbanBoard.Application.Interfaces;
using KanbanBoard.Domain.Entities;

namespace KanbanBoard.Application.Services;

public class ColumnService : IColumnService
{
    private readonly IBoardRepository _boards;

    public ColumnService(IBoardRepository boards) => _boards = boards;

    public async Task<ColumnSummaryResponse> CreateAsync(
        Guid userId, Guid boardId, CreateColumnRequest request, CancellationToken ct = default)
    {
        var board = await GetBoardOrThrowAsync(userId, boardId, ct);

        var column = new BoardColumn
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Position = board.Columns.Count == 0 ? 0 : board.Columns.Max(c => c.Position) + 1,
            BoardId = board.Id
        };

        await _boards.AddColumnAsync(column, ct);
        return ToSummary(column);
    }

    public async Task<ColumnSummaryResponse> RenameAsync(
        Guid userId, Guid boardId, Guid columnId, RenameColumnRequest request, CancellationToken ct = default)
    {
        var board = await GetBoardOrThrowAsync(userId, boardId, ct);
        var column = FindColumnOrThrow(board, columnId);

        column.Name = request.Name.Trim();
        await _boards.SaveChangesAsync(ct);
        return ToSummary(column);
    }

    public async Task<List<ColumnSummaryResponse>> MoveAsync(
        Guid userId, Guid boardId, Guid columnId, MoveColumnRequest request, CancellationToken ct = default)
    {
        var board = await GetBoardOrThrowAsync(userId, boardId, ct);
        var column = FindColumnOrThrow(board, columnId);

        var ordered = board.Columns.OrderBy(c => c.Position).ToList();
        ordered.Remove(column);
        ordered.Insert(Math.Min(request.Position, ordered.Count), column);
        Reindex(ordered);

        await _boards.SaveChangesAsync(ct);
        return ordered.Select(ToSummary).ToList();
    }

    public async Task DeleteAsync(Guid userId, Guid boardId, Guid columnId, CancellationToken ct = default)
    {
        var board = await GetBoardOrThrowAsync(userId, boardId, ct);
        var column = FindColumnOrThrow(board, columnId);

        var remaining = board.Columns
            .Where(c => c.Id != column.Id)
            .OrderBy(c => c.Position)
            .ToList();
        Reindex(remaining);

        await _boards.DeleteColumnAsync(column, ct);
    }

    private async Task<Board> GetBoardOrThrowAsync(Guid userId, Guid boardId, CancellationToken ct)
    {
        var board = await _boards.GetOwnedWithColumnsAsync(boardId, userId, ct);
        return board ?? throw new NotFoundException("Tablero no encontrado.");
    }

    private static BoardColumn FindColumnOrThrow(Board board, Guid columnId) =>
        board.Columns.FirstOrDefault(c => c.Id == columnId)
        ?? throw new NotFoundException("Columna no encontrada.");

    private static void Reindex(List<BoardColumn> columns)
    {
        for (var i = 0; i < columns.Count; i++)
            columns[i].Position = i;
    }

    private static ColumnSummaryResponse ToSummary(BoardColumn column) =>
        new(column.Id, column.Name, column.Position);
}