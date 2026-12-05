using KanbanBoard.Application.DTOs.Auth;
using KanbanBoard.Domain.Entities;

namespace KanbanBoard.Application.Interfaces;

public interface ITokenService
{
    TokenResult GenerateToken(User user);
}