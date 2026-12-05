namespace KanbanBoard.Application.Exceptions;

public class EmailAlreadyRegisteredException : Exception
{
    public EmailAlreadyRegisteredException() : base("El correo ya está registrado.") { }
}