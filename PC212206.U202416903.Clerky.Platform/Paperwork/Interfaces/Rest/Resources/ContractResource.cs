namespace PC212206.U202416903.Clerky.Platform.Paperwork.Interfaces.Rest.Resources;

public record ContractResource(
    int Id,
    Guid Identifier,
    Guid ClientId,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal Value,
    string Currency,
    string Status,
    string Notes
    );
    