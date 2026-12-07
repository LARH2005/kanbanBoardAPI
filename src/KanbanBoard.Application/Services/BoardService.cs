using KanbanBoard.Application.DTOs.Boards;
using KanbanBoard.Application.Exceptions;
using KanbanBoard.Application.Interfaces;
using KanbanBoard.Domain.Entities;

namespace KanbanBoard.Application.Services;

public class BoardService : IBoardService
{
    private static readonly string[] DefaultColumns = { "Por hacer", "En progreso", "Hecho" };

    private readonly IBoardRepository _boards;

    public BoardService(IBoardRepository boards) => _boards = boards;

    public async Task<List<BoardSummaryResponse>> GetAllAsync(Guid userId, CancellationToken ct = default)
    {
        var boards = await _boards.GetAllByOwnerAsync(userId, ct);
        return boards.Select(ToSummary).ToList();
    }

    public async Task<BoardDetailResponse> GetByIdAsync(Guid userId, Guid boardId, CancellationToken ct = default)
    {
        var board = await GetOwnedOrThrowAsync(userId, boardId, includeDetails: true, ct);
        return ToDetail(board);
    }

    public async Task<BoardDetailResponse> CreateAsync(Guid userId, CreateBoardRequest request, CancellationToken ct = default)
    {
        var board = new Board
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            OwnerId = userId
        };

        for (var i = 0; i < DefaultColumns.Length; i++)
        {
            board.Columns.Add(new BoardColumn
            {
                Id = Guid.NewGuid(),
                Name = DefaultColumns[i],
                Position = i
            });
        }

        await _boards.AddAsync(board, ct);
        return ToDetail(board);
    }

    public async Task<BoardSummaryResponse> RenameAsync(Guid userId, Guid boardId, RenameBoardRequest request, CancellationToken ct = default)
    {
        var board = await GetOwnedOrThrowAsync(userId, boardId, includeDetails: false, ct);
        board.Name = request.Name.Trim();
        await _boards.SaveChangesAsync(ct);
        return ToSummary(board);
    }

    public async Task DeleteAsync(Guid userId, Guid boardId, CancellationToken ct = default)
    {
        var board = await GetOwnedOrThrowAsync(userId, boardId, includeDetails: false, ct);
        await _boards.DeleteAsync(board, ct);
    }

    private async Task<Board> GetOwnedOrThrowAsync(Guid userId, Guid boardId, bool includeDetails, CancellationToken ct)
    {
        
        var board = await _boards.GetOwnedAsync(boardId, userId, includeDetails, ct);
        return board ?? throw new NotFoundException("Tablero no encontrado.");
    }

    private static BoardSummaryResponse ToSummary(Board board) =>
        new(board.Id, board.Name, board.CreatedAt);

    private static BoardDetailResponse ToDetail(Board board) =>
        new(board.Id, board.Name, board.CreatedAt,
            board.Columns
                .OrderBy(c => c.Position)
                .Select(c => new ColumnResponse(
                    c.Id, c.Name, c.Position,
                    c.Cards
                        .OrderBy(k => k.Position)
                        .Select(k => new CardResponse(k.Id, k.Title, k.Description, k.Position))
                        .ToList()))
                .ToList());
}