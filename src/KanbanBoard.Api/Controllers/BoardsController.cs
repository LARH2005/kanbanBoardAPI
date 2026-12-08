using KanbanBoard.Api.Extensions;
using KanbanBoard.Application.DTOs.Boards;
using KanbanBoard.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KanbanBoard.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BoardsController : ControllerBase
{
    private readonly IBoardService _boards;

    public BoardsController(IBoardService boards) => _boards = boards;

    [HttpGet]
    public async Task<ActionResult<List<BoardSummaryResponse>>> GetAll(CancellationToken ct) =>
        Ok(await _boards.GetAllAsync(User.GetUserId(), ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BoardDetailResponse>> GetById(Guid id, CancellationToken ct) =>
        Ok(await _boards.GetByIdAsync(User.GetUserId(), id, ct));

    [HttpPost]
    public async Task<ActionResult<BoardDetailResponse>> Create(CreateBoardRequest request, CancellationToken ct)
    {
        var board = await _boards.CreateAsync(User.GetUserId(), request, ct);
        return CreatedAtAction(nameof(GetById), new { id = board.Id }, board);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<BoardSummaryResponse>> Rename(Guid id, RenameBoardRequest request, CancellationToken ct) =>
        Ok(await _boards.RenameAsync(User.GetUserId(), id, request, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _boards.DeleteAsync(User.GetUserId(), id, ct);
        return NoContent();
    }
}