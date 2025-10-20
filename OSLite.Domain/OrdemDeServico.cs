using System.Collections.Generic;
using OSLite.Domain.Exceptions;

namespace OSLite.Domain;

public sealed class OrdemDeServico
{
    private readonly List<ItemDeServico> _itens = new();

    public int Id { get; private set; }

    public DateOnly DataAbertura { get; }

    public StatusOS Status { get; private set; }

    public int ClienteId { get; private set; }

    public Cliente Cliente { get; private set; }

    public IReadOnlyCollection<ItemDeServico> Itens => _itens.AsReadOnly();

    public decimal Total
    {
        get
        {
            decimal total = 0m;
            foreach (var item in _itens)
            {
                total += item.Subtotal;
            }

            return total;
        }
    }

    internal OrdemDeServico(Cliente cliente)
    {
        Cliente = cliente ?? throw new ArgumentNullException(nameof(cliente));
        ClienteId = cliente.Id;
        DataAbertura = DateOnly.FromDateTime(DateTime.Today);
        Status = StatusOS.Aberta;
    }

    public static OrdemDeServico Abrir(Cliente cliente)
    {
        if (cliente is null)
        {
            throw new ArgumentNullException(nameof(cliente));
        }

        var ordem = new OrdemDeServico(cliente);
        ordem.VincularCliente(cliente);
        return ordem;
    }

    public void AdicionarItem(ItemDeServico item)
    {
        if (item is null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        GarantirStatusPermiteAlterarItens();

        _itens.Add(item);
    }

    public void RemoverItem(ItemDeServico item)
    {
        if (item is null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        GarantirStatusPermiteAlterarItens();

        if (!_itens.Remove(item))
        {
            throw new ItemNaoPertenceOrdemException();
        }
    }

    public void IniciarExecucao()
    {
        if (Status != StatusOS.Aberta)
        {
            throw new EstadoDaOrdemInvalidoException("Somente ordens em status Aberta podem iniciar execução.");
        }

        if (_itens.Count == 0)
        {
            throw new OrdemSemItensException();
        }

        Status = StatusOS.EmExecucao;
    }

    public void Concluir()
    {
        if (Status != StatusOS.EmExecucao)
        {
            throw new EstadoDaOrdemInvalidoException("Somente ordens em execução podem ser concluídas.");
        }

        Status = StatusOS.Concluida;
    }

    public void Cancelar()
    {
        if (Status != StatusOS.Aberta && Status != StatusOS.EmExecucao)
        {
            throw new EstadoDaOrdemInvalidoException("Somente ordens abertas ou em execução podem ser canceladas.");
        }

        Status = StatusOS.Cancelada;
    }

    public void TrocarCliente(Cliente novoCliente)
    {
        if (novoCliente is null)
        {
            throw new ArgumentNullException(nameof(novoCliente));
        }

        if (ReferenceEquals(Cliente, novoCliente))
        {
            return;
        }

        Cliente.RemoverOrdem(this);
        Cliente = novoCliente;
        ClienteId = novoCliente.Id;
        novoCliente.AdicionarOrdem(this);
    }

    private void GarantirStatusPermiteAlterarItens()
    {
        if (Status != StatusOS.Aberta && Status != StatusOS.EmExecucao)
        {
            throw new AlteracaoItensNaoPermitidaException(Status);
        }
    }

    private void VincularCliente(Cliente cliente)
    {
        Cliente = cliente;
        ClienteId = cliente.Id;
        cliente.AdicionarOrdem(this);
    }
}
