namespace KanbanBoard.Application.DTOs.Auth;

public record TokenResult(string Token, DateTime ExpiresAtUtc);