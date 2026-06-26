using PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.Aggregate;
using PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.Commands;
using PC212206.U202416903.Clerky.Platform.Shared.Application.Model;

namespace PC212206.U202416903.Clerky.Platform.Paperwork.Application.CommandServices;

public interface IContractCommandService
{
    Task<Result<Contract>> Handle(CreateContractCommand command, CancellationToken cancellationToken);
}
