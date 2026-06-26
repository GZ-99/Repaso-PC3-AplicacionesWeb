using PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.Commands;
using PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.ValueObjects;
using PC212206.U202416903.Clerky.Platform.Shared.Domain.Model.ValueObjects;

namespace PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.Aggregate;

public partial class Contract
{
    public Contract()
    {
        DocumentIdentifier = new ClerkyIdentifier();
        ClientId = new PartyId();
        Period = new ValidityPeriod();
        TotalValue = new MonetaryAmount();
        Status = ContractStatus.Active;
        Notes = null;
    }
    
    public Contract(Guid identifier, Guid clientId, DateOnly startDate, DateOnly endDate,
        decimal value, string currency, string? notes)
    {
        DocumentIdentifier = new ClerkyIdentifier(identifier);
        ClientId = new PartyId(clientId);
        Period = new ValidityPeriod(startDate, endDate);
        TotalValue = new MonetaryAmount(value, currency);
        Status = ContractStatus.Active;
        Notes = notes;
    }

    public Contract(CreateContractCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        DocumentIdentifier = new ClerkyIdentifier(command.Identifier);
        ClientId = new PartyId(command.ClientId);
        Period = new ValidityPeriod(command.StartDate, command.EndDate);
        TotalValue = new MonetaryAmount(command.Value, command.Currency);
        Status = ContractStatus.Active;
        Notes = null;
    }
    
    public int Id { get; }
    public ClerkyIdentifier DocumentIdentifier { get; }
    public PartyId ClientId { get; }
    public ValidityPeriod Period { get; }
    public MonetaryAmount TotalValue { get; }
    public ContractStatus Status { get; }
    public string? Notes { get; }

    public string documentId => DocumentIdentifier.ToString();
    public string clientId => ClientId.ToString();
    public string periodStartDate => Period.periodStartDate;
    public string periodEndDate => Period.periodEndDate;
    public decimal monetaryAmountValue => TotalValue.monetaryAmountValue;
    public string monetaryAmountCurrency => TotalValue.monetaryAmountCurrency;
}
