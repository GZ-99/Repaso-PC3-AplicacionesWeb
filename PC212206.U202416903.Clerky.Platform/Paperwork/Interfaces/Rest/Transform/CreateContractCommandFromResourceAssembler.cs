using PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.Commands;
using PC212206.U202416903.Clerky.Platform.Paperwork.Interfaces.Rest.Resources;

namespace PC212206.U202416903.Clerky.Platform.Paperwork.Interfaces.Rest.Transform;

public class CreateContractCommandFromResourceAssembler
{
    public static CreateContractCommand ToCommandFromResource(CreateContractResource resource)
    {
        if (resource == null)
            throw new ArgumentNullException(nameof(resource),
                "CreateContractResource cannot be null when converting to command.");
        return new CreateContractCommand(resource.Identifier, resource.ClientId,
            resource.StartDate,  resource.EndDate, resource.Value, resource.Currency, 
            resource.Status, resource.Notes);
    }
}
