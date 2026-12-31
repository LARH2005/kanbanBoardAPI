using KanbanBoard.Application.DTOs.Boards;
using KanbanBoard.Application.DTOs.Cards;
using KanbanBoard.Application.Exceptions;
using KanbanBoard.Application.Interfaces;
using KanbanBoard.Domain.Entities;

namespace KanbanBoard.Application.Services;

public class CardService : ICardService
{
    private readonly IBoardRepository _boards;

    public CardService(IBoardRepository boards) => _boards = boards;

    public async Task<CardResponse> CreateAsync(
        Guid userId, Guid boardId, Guid columnId, CreateCardRequest request, CancellationToken ct = default)
    {
        var board = await GetBoardOrThrowAsync(userId, boardId, ct);
        var column = board.Columns.FirstOrDefault(c => c.Id == columnId)
            ?? throw new NotFoundException("Columna no encontrada.");

        var card = new Card
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Description = NormalizeDescription(request.Description),
            Position = column.Cards.Count == 0 ? 0 : column.Cards.Max(k => k.Position) + 1,
            ColumnId = column.Id
        };

        await _boards.AddCardAsync(card, ct);
        return ToCardResponse(card);
    }

    public async Task<CardResponse> UpdateAsync(
        Guid userId, Guid boardId, Guid cardId, UpdateCardRequest request, CancellationToken ct = default)
    {
        var board = await GetBoardOrThrowAsync(userId, boardId, ct);
        var card = FindCardOrThrow(board, cardId);

        card.Title = request.Title.Trim();
        card.Description = NormalizeDescription(request.Description);

        await _boards.SaveChangesAsync(ct);
        return ToCardResponse(card);
    }

    public async Task<List<ColumnResponse>> MoveAsync(
        Guid userId, Guid boardId, Guid cardId, MoveCardRequest request, CancellationToken ct = default)
    {
        var board = await GetBoardOrThrowAsync(userId, boardId, ct);
        var card = FindCardOrThrow(board, cardId);

        var source = board.Columns.First(c => c.Id == card.ColumnId);
        var target = board.Columns.FirstOrDefault(c => c.Id == request.ColumnId!.Value)
            ?? throw new NotFoundException("Columna no encontrada.");

        var sameColumn = source.Id == target.Id;

        // 1. Se saca la tarjeta de la lista de origen.
        var sourceCards = source.Cards.OrderBy(k => k.Position).ToList();
        sourceCards.Remove(card);

        // 2. Se inserta en la lista de destino (la misma lista si no cambia de columna).
        var targetCards = sameColumn
            ? sourceCards
            : target.Cards.OrderBy(k => k.Position).ToList();
        targetCards.Insert(Math.Min(request.Position, targetCards.Count), card);
        card.ColumnId = target.Id;

        // 3. Se renumeran las listas que cambiaron.
        Reindex(targetCards);
        if (!sameColumn)
            Reindex(sourceCards);

        // 4. Todo se guarda en una sola transacción.
        await _boards.SaveChangesAsync(ct);

        var affected = new List<ColumnResponse>();
        if (!sameColumn)
            affected.Add(ToColumnResponse(source, sourceCards));
        affected.Add(ToColumnResponse(target, targetCards));
        return affected;
    }

    public async Task DeleteAsync(Guid userId, Guid boardId, Guid cardId, CancellationToken ct = default)
    {
        var board = await GetBoardOrThrowAsync(userId, boardId, ct);
        var card = FindCardOrThrow(board, cardId);

        var remaining = board.Columns.First(c => c.Id == card.ColumnId).Cards
            .Where(k => k.Id != card.Id)
            .OrderBy(k => k.Position)
            .ToList();
        Reindex(remaining);

        await _boards.DeleteCardAsync(card, ct);
    }

    private async Task<Board> GetBoardOrThrowAsync(Guid userId, Guid boardId, CancellationToken ct)
    {
        var board = await _boards.GetOwnedAsync(boardId, userId, includeDetails: true, ct);
        return board ?? throw new NotFoundException("Tablero no encontrado.");
    }

    private static Card FindCardOrThrow(Board board, Guid cardId) =>
        board.Columns.SelectMany(c => c.Cards).FirstOrDefault(k => k.Id == cardId)
        ?? throw new NotFoundException("Tarjeta no encontrada.");

    private static string? NormalizeDescription(string? description) =>
        string.IsNullOrWhiteSpace(description) ? null : description.Trim();

    private static void Reindex(List<Card> cards)
    {
        for (var i = 0; i < cards.Count; i++)
            cards[i].Position = i;
    }

    private static CardResponse ToCardResponse(Card card) =>
        new(card.Id, card.Title, card.Description, card.Position);

    private static ColumnResponse ToColumnResponse(BoardColumn column, List<Card> cards) =>
        new(column.Id, column.Name, column.Position, cards.Select(ToCardResponse).ToList());
}