namespace OSLite.Domain.Exceptions;

public sealed class EstadoDaOrdemInvalidoException : DomainException
{
    public EstadoDaOrdemInvalidoException(string message)
        : base(message)
    {
    }
}
