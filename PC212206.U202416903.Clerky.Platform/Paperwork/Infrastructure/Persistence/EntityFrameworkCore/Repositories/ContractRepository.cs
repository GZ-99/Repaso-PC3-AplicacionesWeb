using Microsoft.EntityFrameworkCore;
using PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.Aggregate;
using PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Repositories;
using PC212206.U202416903.Clerky.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using PC212206.U202416903.Clerky.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace PC212206.U202416903.Clerky.Platform.Paperwork.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class ContractRepository(AppDbContext context) : BaseRepository<Contract>(context), IContractRepository
{
    public async Task<bool> ExistsByDocumentIdentifier(Guid documentIdentifier, CancellationToken cancellationToken)
    {
        return await Context.Set<Contract>()
            .AnyAsync(contract => contract.DocumentIdentifier.Identifier == documentIdentifier, cancellationToken);
    }
}
