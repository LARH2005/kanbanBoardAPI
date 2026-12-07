using KanbanBoard.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace KanbanBoard.Api.ErrorHandling;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) => _logger = logger;

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, title) = exception switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, "Recurso no encontrado"),
            EmailAlreadyRegisteredException => (StatusCodes.Status409Conflict, "Correo duplicado"),
            InvalidCredentialsException => (StatusCodes.Status401Unauthorized, "Credenciales inválidas"),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "No autorizado"),
            _ => (StatusCodes.Status500InternalServerError, "Error interno del servidor")
        };

        var isServerError = status == StatusCodes.Status500InternalServerError;
        if (isServerError)
            _logger.LogError(exception, "Excepción no controlada");

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = isServerError ? "Ocurrió un error inesperado." : exception.Message
        }, cancellationToken);

        return true;
    }
}