using Cortex.Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using PC212206.U202416903.Clerky.Platform.Paperwork.Application.CommandServices;
using PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model;
using PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.Aggregate;
using PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.Commands;
using PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Repositories;
using PC212206.U202416903.Clerky.Platform.Shared.Application.Model;
using PC212206.U202416903.Clerky.Platform.Shared.Domain.Repositories;
using PC212206.U202416903.Clerky.Platform.Shared.Resources.Errors;

namespace PC212206.U202416903.Clerky.Platform.Paperwork.Application.Internal.CommandServices;

public class ContractCommandService(
    IContractRepository contractRepository,
    IUnitOfWork unitOfWork,
    IMediator domainEventPublisher,
    IStringLocalizer<ErrorMessages> localizer)
    : IContractCommandService
{
    private readonly IStringLocalizer<ErrorMessages> _localizer = localizer;

    public async Task<Result<Contract>> Handle(CreateContractCommand command, CancellationToken cancellationToken)
    {
        var contract = new Contract(command);
        try
        {
            await contractRepository.AddAsync(contract, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            
            return Result<Contract>.Success(contract);
        }
        catch (OperationCanceledException)
        {
            return Result<Contract>.Failure(PaperWorkError.OperationCancelled,
                _localizer[nameof(PaperWorkError.OperationCancelled)]);
        }
        catch (DbUpdateException)
        {
            return Result<Contract>.Failure(PaperWorkError.DatabaseError,
                _localizer[nameof(PaperWorkError.DatabaseError)]);
        }
        catch (Exception)
        {
            return Result<Contract>.Failure(PaperWorkError.InternalServerError,
                _localizer[nameof(PaperWorkError.InternalServerError)]);
        }
    }
}
