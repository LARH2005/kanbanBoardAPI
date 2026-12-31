using KanbanBoard.Api.Extensions;
using KanbanBoard.Application.DTOs.Boards;
using KanbanBoard.Application.DTOs.Cards;
using KanbanBoard.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KanbanBoard.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/boards/{boardId:guid}")]
public class CardsController : ControllerBase
{
    private readonly ICardService _cards;

    public CardsController(ICardService cards) => _cards = cards;

    [HttpPost("columns/{columnId:guid}/cards")]
    public async Task<ActionResult<CardResponse>> Create(
        Guid boardId, Guid columnId, CreateCardRequest request, CancellationToken ct)
    {
        var card = await _cards.CreateAsync(User.GetUserId(), boardId, columnId, request, ct);
        return StatusCode(StatusCodes.Status201Created, card);
    }

    [HttpPut("cards/{cardId:guid}")]
    public async Task<ActionResult<CardResponse>> Update(
        Guid boardId, Guid cardId, UpdateCardRequest request, CancellationToken ct) =>
        Ok(await _cards.UpdateAsync(User.GetUserId(), boardId, cardId, request, ct));

    [HttpPut("cards/{cardId:guid}/move")]
    public async Task<ActionResult<List<ColumnResponse>>> Move(
        Guid boardId, Guid cardId, MoveCardRequest request, CancellationToken ct) =>
        Ok(await _cards.MoveAsync(User.GetUserId(), boardId, cardId, request, ct));

    [HttpDelete("cards/{cardId:guid}")]
    public async Task<IActionResult> Delete(Guid boardId, Guid cardId, CancellationToken ct)
    {
        await _cards.DeleteAsync(User.GetUserId(), boardId, cardId, ct);
        return NoContent();
    }
}