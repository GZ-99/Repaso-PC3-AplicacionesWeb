using PC212206.U202416903.Clerky.Platform.Paperwork.Application.QueryServices;
using PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.Aggregate;
using PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.Queries;
using PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Repositories;

namespace PC212206.U202416903.Clerky.Platform.Paperwork.Application.Internal.QueryServices;

public class ContractQueryService(IContractRepository contractRepository) : IContractQueryService
{
    public async Task<Contract?> Handle(GetContractByIdQuery query, CancellationToken cancellationToken)
    {
        return await contractRepository.FindByIdAsync(query.ContractId, cancellationToken);
    }

    public async Task<IEnumerable<Contract>> Handle(GetAllContractsQuery query, CancellationToken cancellationToken)
    {
        return await contractRepository.ListAsync(cancellationToken);
    }
}
