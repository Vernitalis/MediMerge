namespace MediMerge.Application.Features.Results.Commands;

using MediatR;
using MediMerge.Application.DTOs.Results;
using MediMerge.Application.Interfaces;
using MediMerge.Application.ProcessingPipeline;
using MediMerge.Domain.Common;

public sealed record ProcessMedicalResultCommand(
    string Source,
    string RawData,
    string? PatientName = null) : IRequest<Result<ProcessedMedicalResultDto>>;

public sealed class ProcessMedicalResultCommandHandler(
    ResultProcessor resultProcessor,
    IMedicalResultRepository repository)
    : IRequestHandler<ProcessMedicalResultCommand, Result<ProcessedMedicalResultDto>>
{
    public async Task<Result<ProcessedMedicalResultDto>> Handle(
        ProcessMedicalResultCommand request,
        CancellationToken cancellationToken)
    {
        LabAdapterData input = new(request.Source, request.RawData, request.PatientName);
        Result<ResultProcessingContext> processingResult = await resultProcessor.ProcessAsync(input, cancellationToken);
        if (processingResult.IsFailure)
        {
            ErrorContext error = processingResult.Error
                ?? ApplicationErrors.Unexpected(
                    "pipeline.error.missing",
                    "Pipeline returned a failure without error context.");
            return Result<ProcessedMedicalResultDto>.Failure(error);
        }

        if (processingResult.Value?.Result is null)
        {
            return Result<ProcessedMedicalResultDto>.Failure(
                ApplicationErrors.Unexpected(
                    "pipeline.result.missing",
                    "Pipeline completed without producing a MedicalResult."));
        }

        ResultProcessingContext context = processingResult.Value;
        if (context.Result is null)
        {
            return Result<ProcessedMedicalResultDto>.Failure(
                ApplicationErrors.Unexpected(
                    "pipeline.result.missing",
                    "Pipeline completed without producing a MedicalResult."));
        }

        await repository.SaveAsync(context.Result, cancellationToken);
        context.MarkPersisted();

        ProcessedMedicalResultDto response = new(
            context.Result.Id,
            context.Result.PatientName,
            context.Result.TestName,
            context.Result.Result,
            context.Result.Scale,
            context.Severity,
            context.IsValid,
            context.IsPersisted);

        return Result<ProcessedMedicalResultDto>.Success(response);
    }
}
