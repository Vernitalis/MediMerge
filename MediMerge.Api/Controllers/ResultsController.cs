using MediatR;
using Microsoft.AspNetCore.Mvc;
using MediMerge.Application.DTOs.Results;
using MediMerge.Application.Features.Results.Commands;
using MediMerge.Application.Features.Results.Queries;
using MediMerge.Domain.Common;

namespace MediMerge.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ResultsController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MedicalResultDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        Result<IReadOnlyList<MedicalResultDto>> result = await sender.Send(new GetAllMedicalResultsQuery(), cancellationToken);
        return ToActionResult(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MedicalResultDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        Result<MedicalResultDto> result = await sender.Send(new GetMedicalResultByIdQuery(id), cancellationToken);
        return ToActionResult(result);
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<IReadOnlyList<PatientResultDashboardDto>>> GetDashboard(
        CancellationToken cancellationToken)
    {
        Result<IReadOnlyList<PatientResultDashboardDto>> dashboardResult =
            await sender.Send(new GetDashboardResultsQuery(), cancellationToken);

        return ToActionResult(dashboardResult);
    }

    [HttpPost]
    public async Task<ActionResult<ProcessedMedicalResultDto>> Post(
        [FromBody] IngestMedicalResultRequest request,
        CancellationToken cancellationToken)
    {
        Result<ProcessedMedicalResultDto> result = await sender.Send(
            new ProcessMedicalResultCommand(request.Source, request.RawData, request.PatientName),
            cancellationToken);

        return ToActionResult(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteById(Guid id, CancellationToken cancellationToken)
    {
        Result<bool> deleteResult = await sender.Send(new DeleteMedicalResultByIdCommand(id), cancellationToken);
        if (deleteResult.IsFailure)
        {
            return ToProblem(deleteResult.Error);
        }

        return NoContent();
    }

    [HttpDelete]
    public async Task<ActionResult<DeleteAllResultsResponseDto>> DeleteAll(CancellationToken cancellationToken)
    {
        Result<DeleteAllResultsResponseDto> result = await sender.Send(new DeleteAllMedicalResultsCommand(), cancellationToken);
        return ToActionResult(result);
    }

    private ActionResult<TPayload> ToActionResult<TPayload>(Result<TPayload> result) where TPayload : notnull
    {
        if (result.IsSuccess && result.Value is not null)
        {
            return Ok(result.Value);
        }

        return ToProblem(result.Error);
    }

    private ActionResult ToProblem(ErrorContext? error)
    {
        ErrorContext resolvedError = error
            ?? ApplicationErrors.Unexpected("api.unknown", "Request failed with an unknown error.");

        ProblemDetails problem = new()
        {
            Title = resolvedError.Code,
            Detail = resolvedError.Message,
            Status = resolvedError.StatusCode,
            Type = $"https://httpstatuses.com/{resolvedError.StatusCode}"
        };

        return new ObjectResult(problem)
        {
            StatusCode = resolvedError.StatusCode
        };
    }
}