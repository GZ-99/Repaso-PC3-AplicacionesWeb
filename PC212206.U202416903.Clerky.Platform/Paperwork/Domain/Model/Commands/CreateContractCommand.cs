namespace PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.Commands;

public record CreateContractCommand(
    Guid Identifier,
    Guid ClientId,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal Value,
    string Currency,
    string Status,
    string Notes
    );
