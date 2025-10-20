using OSLite.Domain;

namespace OSLite.Domain.Tests;

public class ItemDeServicoTests
{
    [Fact]
    public void ItemDeServico_DeveCalcularSubtotalCorretamente()
    {
        var item = new ItemDeServico("Troca de filtro", 2, new Money(50m));

        Assert.Equal(100m, item.Subtotal);
    }

    [Fact]
    public void ItemDeServico_DeveRegistrarCategoriaInformada()
    {
        var item = new ItemDeServico("Troca de óleo", 1, new Money(80m), CategoriaItem.MaoDeObra);

        Assert.Equal(CategoriaItem.MaoDeObra, item.Categoria);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void ItemDeServico_DeveLancarExcecao_QuandoDescricaoForVazia(string descricao)
    {
        void Act() => _ = new ItemDeServico(descricao, 1, new Money(10m));

        Assert.Throws<ArgumentException>(Act);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ItemDeServico_DeveLancarExcecao_QuandoQuantidadeForZeroOuNegativa(int quantidade)
    {
        void Act() => _ = new ItemDeServico("Diagnóstico", quantidade, new Money(10m));

        Assert.Throws<ArgumentOutOfRangeException>(Act);
    }
}
