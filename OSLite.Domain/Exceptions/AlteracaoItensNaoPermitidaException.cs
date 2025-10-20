using OSLite.Domain;

namespace OSLite.Domain.Exceptions;

public sealed class AlteracaoItensNaoPermitidaException : DomainException
{
    public AlteracaoItensNaoPermitidaException(StatusOS status)
        : base($"Itens só podem ser modificados quando a ordem está Aberta ou Em Execução. Status atual: {status}.")
    {
    }
}
