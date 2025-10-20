using OSLite.Domain;

namespace OSLite.Domain.Tests;

public class ClienteTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Cliente_DeveLancarExcecao_QuandoNomeForInvalido(string nome)
    {
        void Act() => _ = new Cliente(1, nome, new Email("email@dominio.com"), "11999999999");

        Assert.Throws<ArgumentException>(Act);
    }
}
