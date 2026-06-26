using PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.Aggregate;
using PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.Queries;

namespace PC212206.U202416903.Clerky.Platform.Paperwork.Application.QueryServices;

public interface IContractQueryService
{
    Task<Contract?> Handle(GetContractByIdQuery query, CancellationToken cancellationToken);
    Task<IEnumerable<Contract>> Handle(GetAllContractsQuery query, CancellationToken cancellationToken);
}
