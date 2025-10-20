using System.Text.RegularExpressions;

namespace OSLite.Domain;

public sealed record Email
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public string Address { get; }

    public Email(string address)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            throw new ArgumentException("O endereço de e-mail não pode ser vazio.", nameof(address));
        }

        if (!EmailRegex.IsMatch(address))
        {
            throw new ArgumentException("O endereço de e-mail informado é inválido.", nameof(address));
        }

        Address = address;
    }

    public override string ToString() => Address;
}
