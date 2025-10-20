using System.Collections.Generic;
using OSLite.Domain.Exceptions;

namespace OSLite.Domain;

public sealed class Cliente
{
    private readonly List<OrdemDeServico> _ordens = new();

    public int Id { get; }

    public string Nome { get; }

    public Email Email { get; }

    public string Telefone { get; }

    public IReadOnlyCollection<OrdemDeServico> Ordens => _ordens.AsReadOnly();

    public Cliente(int id, string nome, Email email, string telefone)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do cliente não pode ser vazio.", nameof(nome));
        }

        Nome = nome;
        Id = id;
        Email = email ?? throw new ArgumentNullException(nameof(email));
        Telefone = telefone ?? throw new ArgumentNullException(nameof(telefone));
    }

    internal void AdicionarOrdem(OrdemDeServico ordem)
    {
        if (ordem is null)
        {
            throw new ArgumentNullException(nameof(ordem));
        }

        if (_ordens.Contains(ordem))
        {
            throw new OrdemJaAssociadaAoClienteException();
        }

        _ordens.Add(ordem);
    }

    internal void RemoverOrdem(OrdemDeServico ordem)
    {
        if (ordem is null)
        {
            throw new ArgumentNullException(nameof(ordem));
        }

        if (!_ordens.Remove(ordem))
        {
            throw new OrdemNaoAssociadaAoClienteException();
        }
    }
}
