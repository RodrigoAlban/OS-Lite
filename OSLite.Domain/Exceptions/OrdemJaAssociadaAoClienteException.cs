namespace OSLite.Domain.Exceptions;

public sealed class OrdemJaAssociadaAoClienteException : DomainException
{
    public OrdemJaAssociadaAoClienteException()
        : base("A ordem já está associada a este cliente.")
    {
    }
}
