namespace OSLite.Domain;

public readonly record struct Money
{
    public decimal Value { get; }

    public Money(decimal value)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "O valor monetário não pode ser negativo.");
        }

        Value = value;
    }
}
