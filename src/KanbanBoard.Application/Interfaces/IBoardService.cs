using KanbanBoard.Application.DTOs.Boards;

namespace KanbanBoard.Application.Interfaces;

public interface IBoardService
{
    Task<List<BoardSummaryResponse>> GetAllAsync(Guid userId, CancellationToken ct = default);
    Task<BoardDetailResponse> GetByIdAsync(Guid userId, Guid boardId, CancellationToken ct = default);
    Task<BoardDetailResponse> CreateAsync(Guid userId, CreateBoardRequest request, CancellationToken ct = default);
    Task<BoardSummaryResponse> RenameAsync(Guid userId, Guid boardId, RenameBoardRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid userId, Guid boardId, CancellationToken ct = default);
}