using OSLite.Domain;

namespace OSLite.Domain.Tests;

public class EmailTests
{
    [Theory]
    [InlineData("usuario")]
    [InlineData("usuario@")] 
    [InlineData("@dominio.com")]
    [InlineData("usuario@dominio")]
    [InlineData("usuario@@dominio.com")]
    public void Email_DeveLancarExcecao_QuandoFormatoForInvalido(string address)
    {
        void Act() => _ = new Email(address);

        Assert.Throws<ArgumentException>(Act);
    }

    [Fact]
    public void Email_DeveAceitarFormatoValido()
    {
        var email = new Email("usuario@dominio.com");

        Assert.Equal("usuario@dominio.com", email.Address);
    }
}
