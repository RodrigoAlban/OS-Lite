namespace OSLite.Domain;

public sealed class ItemDeServico
{
    public string Descricao { get; }

    public int Quantidade { get; }

    public Money PrecoUnitario { get; }

    public CategoriaItem Categoria { get; }

    public decimal Subtotal => PrecoUnitario.Value * Quantidade;

    public ItemDeServico(string descricao, int quantidade, Money precoUnitario, CategoriaItem categoria = CategoriaItem.Diagnostico)
    {
        if (string.IsNullOrWhiteSpace(descricao))
        {
            throw new ArgumentException("A descrição do item não pode ser vazia.", nameof(descricao));
        }

        if (quantidade <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantidade), "A quantidade do item deve ser maior que zero.");
        }

        Descricao = descricao;
        Quantidade = quantidade;
        PrecoUnitario = precoUnitario;
        Categoria = categoria;
    }
}
