namespace PC212206.U202416903.Clerky.Platform.Shared.Domain.Model.ValueObjects;

public record MonetaryAmount
{
    public MonetaryAmount() : this(0, string.Empty) {}
    
    public MonetaryAmount(decimal value, string currency)
    {
        if (value <= decimal.Zero)
            throw new ArgumentException("Value cannot be less than zero.", nameof(value));
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentNullException("Currency cannot be null.", nameof(currency));

        Value = value;
        Currency = currency;
    }
    
    public decimal Value { get; }
    public string Currency { get; }

    decimal CalculateNewTotal(decimal factor)
    {
        if (factor < decimal.Zero)
            throw new ArgumentException("Factor cannot be negative.", nameof(factor));
        return (factor * Value);
    }

    public decimal monetaryAmountValue => Value;
    public string monetaryAmountCurrency => Currency;
}
