using OSLite.Domain;
using OSLite.Domain.Exceptions;

namespace OSLite.Domain.Tests;

public class OrdemDeServicoTests
{
    [Fact]
    public void OrdemDeServico_Total_DeveSerSomaDosSubtotaisDosItens()
    {
        var cliente = CriarCliente();
        var ordem = OrdemDeServico.Abrir(cliente);
        ordem.AdicionarItem(new ItemDeServico("Diagnóstico", 1, new Money(100m)));
        ordem.AdicionarItem(new ItemDeServico("Substituição de peça", 2, new Money(50m)));

        Assert.Equal(200m, ordem.Total);
    }

    [Fact]
    public void OrdemDeServico_NaoDeveIniciarExecucao_QuandoNaoTiverItens()
    {
        var ordem = OrdemDeServico.Abrir(CriarCliente());

        void Act() => ordem.IniciarExecucao();

    Assert.Throws<OrdemSemItensException>(Act);
    }

    [Fact]
    public void OrdemDeServico_DeveIniciarExecucao_QuandoTiverItensEStatusForAberta()
    {
        var ordem = OrdemDeServico.Abrir(CriarCliente());
        ordem.AdicionarItem(new ItemDeServico("Diagnóstico", 1, new Money(50m)));

        ordem.IniciarExecucao();

        Assert.Equal(StatusOS.EmExecucao, ordem.Status);
    }

    [Fact]
    public void OrdemDeServico_NaoDeveAdicionarItens_QuandoStatusForConcluida()
    {
        var ordem = OrdemDeServico.Abrir(CriarCliente());
        ordem.AdicionarItem(new ItemDeServico("Diagnóstico", 1, new Money(50m)));
        ordem.IniciarExecucao();
        ordem.Concluir();

        void Act() => ordem.AdicionarItem(new ItemDeServico("Peça extra", 1, new Money(20m)));

    Assert.Throws<AlteracaoItensNaoPermitidaException>(Act);
    }

    [Fact]
    public void OrdemDeServico_NaoDeveAdicionarItens_QuandoStatusForCancelada()
    {
        var ordem = OrdemDeServico.Abrir(CriarCliente());
        ordem.Cancelar();

        void Act() => ordem.AdicionarItem(new ItemDeServico("Peça extra", 1, new Money(20m)));

    Assert.Throws<AlteracaoItensNaoPermitidaException>(Act);
    }

    [Fact]
    public void OrdemDeServico_DeveRemoverItem_QuandoItemPertencer()
    {
        var ordem = OrdemDeServico.Abrir(CriarCliente());
        var item = new ItemDeServico("Diagnóstico", 1, new Money(80m));
        ordem.AdicionarItem(item);

        ordem.RemoverItem(item);

        Assert.Empty(ordem.Itens);
    }

    [Fact]
    public void OrdemDeServico_NaoDeveRemoverItem_QuandoItemNaoPertence()
    {
        var ordem = OrdemDeServico.Abrir(CriarCliente());
        var itemOutro = new ItemDeServico("Diagnóstico", 1, new Money(80m));

        void Act() => ordem.RemoverItem(itemOutro);

        Assert.Throws<ItemNaoPertenceOrdemException>(Act);
    }

    [Fact]
    public void OrdemDeServico_DeveSeguirFluxoDeStatus_Aberta_EmExecucao_Concluida()
    {
        var ordem = OrdemDeServico.Abrir(CriarCliente());
        ordem.AdicionarItem(new ItemDeServico("Diagnóstico", 1, new Money(80m)));

        Assert.Equal(StatusOS.Aberta, ordem.Status);

        ordem.IniciarExecucao();
        Assert.Equal(StatusOS.EmExecucao, ordem.Status);

        ordem.Concluir();
        Assert.Equal(StatusOS.Concluida, ordem.Status);
    }

    [Fact]
    public void OrdemDeServico_NaoDeveConcluir_QuandoNaoEstiverEmExecucao()
    {
        var ordem = OrdemDeServico.Abrir(CriarCliente());

        void Act() => ordem.Concluir();

        Assert.Throws<EstadoDaOrdemInvalidoException>(Act);
    }

    [Fact]
    public void OrdemDeServico_DeveSerCancelada_QuandoStatusAbertaOuEmExecucao()
    {
        var ordemAberta = OrdemDeServico.Abrir(CriarCliente());
        ordemAberta.Cancelar();

        Assert.Equal(StatusOS.Cancelada, ordemAberta.Status);

        var ordemEmExecucao = OrdemDeServico.Abrir(CriarCliente());
        ordemEmExecucao.AdicionarItem(new ItemDeServico("Diagnóstico", 1, new Money(80m)));
        ordemEmExecucao.IniciarExecucao();
        ordemEmExecucao.Cancelar();

        Assert.Equal(StatusOS.Cancelada, ordemEmExecucao.Status);
    }

    [Fact]
    public void AbrirOrdem_DeveAdicionarOrdemNaColecaoDoCliente_ESincronizarReferencia()
    {
        var cliente = CriarCliente();

        var ordem = OrdemDeServico.Abrir(cliente);

        Assert.Contains(ordem, cliente.Ordens);
        Assert.Equal(cliente, ordem.Cliente);
        Assert.Equal(cliente.Id, ordem.ClienteId);
    }

    [Fact]
    public void TrocarCliente_DeveRemoverOrdemDoClienteAntigo_EAdicionarNoNovo()
    {
        var clienteAntigo = CriarCliente();
        var clienteNovo = new Cliente(2, "Ciclano", new Email("ciclano@example.com"), "1188888888");
        var ordem = OrdemDeServico.Abrir(clienteAntigo);

        ordem.TrocarCliente(clienteNovo);

        Assert.DoesNotContain(ordem, clienteAntigo.Ordens);
        Assert.Contains(ordem, clienteNovo.Ordens);
        Assert.Equal(clienteNovo, ordem.Cliente);
        Assert.Equal(clienteNovo.Id, ordem.ClienteId);
    }

    private static Cliente CriarCliente()
    {
        return new Cliente(1, "Fulano de Tal", new Email("fulano@example.com"), "11999999999");
    }
}
