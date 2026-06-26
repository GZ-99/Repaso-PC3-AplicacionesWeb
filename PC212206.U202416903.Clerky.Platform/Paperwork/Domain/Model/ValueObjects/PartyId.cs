namespace PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.ValueObjects;

public sealed record PartyId
{
    public PartyId() : this(Guid.NewGuid()) {}
    
    public PartyId(Guid clientId)
    {
        if (clientId == Guid.Empty)
            throw new ArgumentException("ClientId cannot be empty ", nameof(clientId));
        this.ClientId = clientId;
    }
    
    public Guid ClientId { get; }
    
    public override string ToString() => ClientId.ToString();
}
