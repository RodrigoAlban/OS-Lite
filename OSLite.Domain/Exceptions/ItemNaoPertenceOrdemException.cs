namespace OSLite.Domain.Exceptions;

public sealed class ItemNaoPertenceOrdemException : DomainException
{
    public ItemNaoPertenceOrdemException()
        : base("O item informado não pertence à ordem.")
    {
    }
}
