namespace OSLite.Domain.Exceptions;

public sealed class OrdemNaoAssociadaAoClienteException : DomainException
{
    public OrdemNaoAssociadaAoClienteException()
        : base("A ordem não está associada a este cliente.")
    {
    }
}
