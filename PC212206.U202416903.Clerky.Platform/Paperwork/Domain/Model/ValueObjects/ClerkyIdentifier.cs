namespace PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.ValueObjects;

public sealed record ClerkyIdentifier
{
    public ClerkyIdentifier() : this(Guid.NewGuid()) {}
    
    public ClerkyIdentifier(Guid identifier)
    {
        if (identifier == Guid.Empty)
            throw new ArgumentException("ClerkyIdentifier cannot be empty ", nameof(identifier));
        this.Identifier = identifier;
    }
    
    public Guid Identifier { get; }
    
    public override string ToString() => Identifier.ToString();
}
