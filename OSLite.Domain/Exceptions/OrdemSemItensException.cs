namespace OSLite.Domain.Exceptions;

public sealed class OrdemSemItensException : DomainException
{
    public OrdemSemItensException()
        : base("Não é possível iniciar a execução sem itens na ordem.")
    {
    }
}
