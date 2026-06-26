using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using PC212206.U202416903.Clerky.Platform.Paperwork.Application.CommandServices;
using PC212206.U202416903.Clerky.Platform.Paperwork.Application.QueryServices;
using PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.Queries;
using PC212206.U202416903.Clerky.Platform.Paperwork.Interfaces.Rest.Resources;
using PC212206.U202416903.Clerky.Platform.Paperwork.Interfaces.Rest.Transform;
using PC212206.U202416903.Clerky.Platform.Shared.Interfaces.Rest.ProblemDetails;
using PC212206.U202416903.Clerky.Platform.Shared.Resources.Errors;
using Swashbuckle.AspNetCore.Annotations;

namespace PC212206.U202416903.Clerky.Platform.Paperwork.Interfaces.Rest;

[ApiController]
[Route("/api/v1/contracts")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available Contract endpoints")]
public class ContractsController(
    IContractQueryService contractQueryService,
    IContractCommandService contractCommandService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;
    
    [HttpGet("{contractId:int}")]
    [SwaggerOperation(
        Summary = "Get a contract by its id",
        Description = "Get a contract by its id",
        OperationId = "GetContractById")]
    [SwaggerResponse(StatusCodes.Status200OK, "The contract was found", typeof(ContractResource))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "The contract was not found")]
    public async Task<IActionResult> GetContractById([FromRoute] int contractId, CancellationToken cancellationToken)
    {
        var getContractByIdQuery = new GetContractByIdQuery(contractId);
        var contract = await contractQueryService.Handle(getContractByIdQuery, cancellationToken);

        return PaperworkActionResultAssembler.ToActionResultFromGetContractByIdResult(
            this,
            contract,
            _errorLocalizer,
            _problemDetailsFactory,
            foundContract => Ok(ContractResourceFromEntityAssembler.ToResourceFromEntity(foundContract))
        );
    }

    [HttpPost]
    [SwaggerOperation(
        Summary = "Create a contract",
        Description = "Create a contract",
        OperationId = "Createcontract")]
    [SwaggerResponse(StatusCodes.Status201Created, "The contract was created successfully", typeof(ContractResource))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "The contract was not created")]
    public async Task<IActionResult> CreateContract([FromBody] CreateContractResource resource,
        CancellationToken cancellationToken)
    {
        var createContractCommand = CreateContractCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await contractCommandService.Handle(createContractCommand, cancellationToken);

        return PaperworkActionResultAssembler.ToActionResultFromCreateContractResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            createdContract => CreatedAtAction(nameof(GetContractById), new { contractId = createdContract.Id },
                ContractResourceFromEntityAssembler.ToResourceFromEntity(createdContract))
        );
    }
    
    [HttpGet]
    [SwaggerOperation(
        Summary = "Get all contracts",
        Description = "Get all contracts",
        OperationId = "GetAllContracts")]
    [SwaggerResponse(StatusCodes.Status200OK, "The contracts were found", typeof(IEnumerable<ContractResource>))]
    public async Task<IActionResult> GetAllContracts(CancellationToken cancellationToken)
    {
        var getAllContractsQuery = new GetAllContractsQuery();
        var contracts = await contractQueryService.Handle(getAllContractsQuery, cancellationToken);
        var contractResources = contracts.Select(ContractResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(contractResources);
    }
}
