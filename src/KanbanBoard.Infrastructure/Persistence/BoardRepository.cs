using KanbanBoard.Application.Interfaces;
using KanbanBoard.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KanbanBoard.Infrastructure.Persistence;

public class BoardRepository : IBoardRepository
{
    private readonly AppDbContext _db;

    public BoardRepository(AppDbContext db) => _db = db;

    public Task<List<Board>> GetAllByOwnerAsync(Guid ownerId, CancellationToken ct = default) =>
        _db.Boards
            .AsNoTracking()
            .Where(b => b.OwnerId == ownerId)
            .OrderBy(b => b.CreatedAt)
            .ToListAsync(ct);

    public Task<Board?> GetOwnedAsync(Guid boardId, Guid ownerId, bool includeDetails = false, CancellationToken ct = default)
    {
        IQueryable<Board> query = _db.Boards;

        if (includeDetails)
            query = query.Include(b => b.Columns).ThenInclude(c => c.Cards);

        return query.FirstOrDefaultAsync(b => b.Id == boardId && b.OwnerId == ownerId, ct);
    }

    public async Task AddAsync(Board board, CancellationToken ct = default)
    {
        _db.Boards.Add(board);
        await _db.SaveChangesAsync(ct);
    }

    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);

    public async Task DeleteAsync(Board board, CancellationToken ct = default)
    {
        _db.Boards.Remove(board);
        await _db.SaveChangesAsync(ct);
    }

    public Task<Board?> GetOwnedWithColumnsAsync(Guid boardId, Guid ownerId, CancellationToken ct = default) =>
        _db.Boards
        .Include(b => b.Columns)
        .FirstOrDefaultAsync(b => b.Id == boardId && b.OwnerId == ownerId, ct);

    public async Task AddColumnAsync(BoardColumn column, CancellationToken ct = default)
    {
        _db.BoardColumns.Add(column);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteColumnAsync(BoardColumn column, CancellationToken ct = default)
    {
        _db.BoardColumns.Remove(column);
        await _db.SaveChangesAsync(ct);
    }

        public async Task AddCardAsync(Card card, CancellationToken ct = default)
    {
        _db.Cards.Add(card);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteCardAsync(Card card, CancellationToken ct = default)
    {
        _db.Cards.Remove(card);
        await _db.SaveChangesAsync(ct);
    }
}