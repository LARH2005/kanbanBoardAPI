using KanbanBoard.Api.Extensions;
using KanbanBoard.Application.DTOs.Columns;
using KanbanBoard.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KanbanBoard.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/boards/{boardId:guid}/columns")]
public class ColumnsController : ControllerBase
{
    private readonly IColumnService _columns;

    public ColumnsController(IColumnService columns) => _columns = columns;

    [HttpPost]
    public async Task<ActionResult<ColumnSummaryResponse>> Create(
        Guid boardId, CreateColumnRequest request, CancellationToken ct)
    {
        var column = await _columns.CreateAsync(User.GetUserId(), boardId, request, ct);
        return StatusCode(StatusCodes.Status201Created, column);
    }

    [HttpPut("{columnId:guid}")]
    public async Task<ActionResult<ColumnSummaryResponse>> Rename(
        Guid boardId, Guid columnId, RenameColumnRequest request, CancellationToken ct) =>
        Ok(await _columns.RenameAsync(User.GetUserId(), boardId, columnId, request, ct));

    [HttpPut("{columnId:guid}/move")]
    public async Task<ActionResult<List<ColumnSummaryResponse>>> Move(
        Guid boardId, Guid columnId, MoveColumnRequest request, CancellationToken ct) =>
        Ok(await _columns.MoveAsync(User.GetUserId(), boardId, columnId, request, ct));

    [HttpDelete("{columnId:guid}")]
    public async Task<IActionResult> Delete(Guid boardId, Guid columnId, CancellationToken ct)
    {
        await _columns.DeleteAsync(User.GetUserId(), boardId, columnId, ct);
        return NoContent();
    }
}