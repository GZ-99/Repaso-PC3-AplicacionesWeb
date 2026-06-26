using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model;
using PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.Aggregate;
using PC212206.U202416903.Clerky.Platform.Shared.Application.Model;
using PC212206.U202416903.Clerky.Platform.Shared.Resources.Errors;
using ProblemDetailsFactory = PC212206.U202416903.Clerky.Platform.Shared.Interfaces.Rest.ProblemDetails.ProblemDetailsFactory;

namespace PC212206.U202416903.Clerky.Platform.Paperwork.Interfaces.Rest.Transform;

public static class PaperworkActionResultAssembler
{
    private static int ToStatusCodeFromPaperworkError(PaperWorkError error)
    {
        return error switch
        {
            PaperWorkError.ContractNotFound => StatusCodes.Status404NotFound,

            PaperWorkError.OperationCancelled => StatusCodes.Status409Conflict,
            PaperWorkError.DatabaseError => StatusCodes.Status500InternalServerError,
            PaperWorkError.InternalServerError => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status400BadRequest
        };
    }

    public static IActionResult ToActionResultFromCreateContractResult(
        ControllerBase controller,
        Result<Contract> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Contract, IActionResult> sucessAction)
    {
        if (result.IsSuccess) return sucessAction(result.Value!);

        var statusCode = ToStatusCodeFromPaperworkError((PaperWorkError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, 
            result.Error, result.Message);
    }

    public static IActionResult ToActionResultFromGetContractByIdResult(
        ControllerBase controller,
        Contract? contract,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Contract, IActionResult> successAction)
    {
        if (contract is null)
            return problemDetailsFactory.CreateProblemDetails(
                controller,
                ToStatusCodeFromPaperworkError(PaperWorkError.ContractNotFound),
                PaperWorkError.ContractNotFound,
                errorLocalizer[nameof(PaperWorkError.ContractNotFound)]
            );
        return successAction(contract);
    }
}
