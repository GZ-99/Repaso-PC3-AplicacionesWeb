using PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.Aggregate;
using PC212206.U202416903.Clerky.Platform.Shared.Domain.Repositories;

namespace PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Repositories;

public interface IContractRepository : IBaseRepository<Contract>
{
    Task<bool> ExistsByDocumentIdentifier(Guid documentIdentifier, CancellationToken cancellationToken);
}
