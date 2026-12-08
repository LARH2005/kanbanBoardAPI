using System.Security.Claims;

namespace KanbanBoard.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var sub = user.FindFirstValue("sub");

        return Guid.TryParse(sub, out var id)
            ? id
            : throw new UnauthorizedAccessException("El token no contiene un identificador de usuario válido.");
    }
}