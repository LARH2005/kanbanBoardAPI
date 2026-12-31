using KanbanBoard.Application.DTOs.Boards;
using KanbanBoard.Application.DTOs.Cards;

namespace KanbanBoard.Application.Interfaces;

public interface ICardService
{
    Task<CardResponse> CreateAsync(Guid userId, Guid boardId, Guid columnId, CreateCardRequest request, CancellationToken ct = default);
    Task<CardResponse> UpdateAsync(Guid userId, Guid boardId, Guid cardId, UpdateCardRequest request, CancellationToken ct = default);
    Task<List<ColumnResponse>> MoveAsync(Guid userId, Guid boardId, Guid cardId, MoveCardRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid userId, Guid boardId, Guid cardId, CancellationToken ct = default);
}