using KanbanBoard.Domain.Entities;

namespace KanbanBoard.Application.Interfaces;

public interface IBoardRepository
{
    Task<List<Board>> GetAllByOwnerAsync(Guid ownerId, CancellationToken ct = default);

    
    Task<Board?> GetOwnedAsync(Guid boardId, Guid ownerId, bool includeDetails = false, CancellationToken ct = default);

    Task AddAsync(Board board, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
    Task DeleteAsync(Board board, CancellationToken ct = default);
        Task<Board?> GetOwnedWithColumnsAsync(Guid boardId, Guid ownerId, CancellationToken ct = default);
    Task AddColumnAsync(BoardColumn column, CancellationToken ct = default);
    Task DeleteColumnAsync(BoardColumn column, CancellationToken ct = default);
    Task AddCardAsync(Card card, CancellationToken ct = default);
    Task DeleteCardAsync(Card card, CancellationToken ct = default);
    
}