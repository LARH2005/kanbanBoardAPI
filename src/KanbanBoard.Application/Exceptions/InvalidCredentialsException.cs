namespace KanbanBoard.Application.Exceptions;

public class InvalidCredentialsException : Exception
{
    public InvalidCredentialsException() : base("Correo o contraseña incorrectos.") { }
}