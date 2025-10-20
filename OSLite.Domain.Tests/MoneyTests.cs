using OSLite.Domain;

namespace OSLite.Domain.Tests;

public class MoneyTests
{
    [Fact]
    public void Money_DeveLancarExcecao_QuandoValorForNegativo()
    {
        void Act() => _ = new Money(-1m);

        Assert.Throws<ArgumentOutOfRangeException>(Act);
    }
}
