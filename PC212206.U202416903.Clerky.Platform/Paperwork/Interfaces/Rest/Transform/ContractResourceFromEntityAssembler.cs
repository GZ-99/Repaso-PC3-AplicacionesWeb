using PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.Aggregate;
using PC212206.U202416903.Clerky.Platform.Paperwork.Interfaces.Rest.Resources;

namespace PC212206.U202416903.Clerky.Platform.Paperwork.Interfaces.Rest.Transform;

public class ContractResourceFromEntityAssembler
{
    public static ContractResource ToResourceFromEntity(Contract entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity),
                "Contract entity cannot be null when converting to resource.");
        return new ContractResource(
            entity.Id,
            entity.DocumentIdentifier.Identifier,
            entity.ClientId.ClientId,
            entity.Period.StartDate,
            entity.Period.EndDate,
            entity.TotalValue.Value,
            entity.TotalValue.Currency,
            entity.Status.ToString(),
            entity.Notes ?? string.Empty);
    }
}