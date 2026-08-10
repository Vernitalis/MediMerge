namespace MediMerge.Application.ProcessingPipeline.Filters;

using MediMerge.Domain.Common;

public sealed class IngestFilter : IPipe<ResultProcessingContext>
{
    public ValueTask<Result<ResultProcessingContext>> ProcessAsync(
        ResultProcessingContext context,
        CancellationToken cancellationToken = default)
    {
        if (context is null)
        {
            return ValueTask.FromResult(Result<ResultProcessingContext>.Failure(
                ApplicationErrors.Validation("pipeline.context.required", "Pipeline context is required.")));
        }

        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(context.Input.Source))
        {
            return ValueTask.FromResult(Result<ResultProcessingContext>.Failure(
                ApplicationErrors.Validation("ingest.source.required", "Input source is required.")));
        }

        if (string.IsNullOrWhiteSpace(context.Input.RawData))
        {
            return ValueTask.FromResult(Result<ResultProcessingContext>.Failure(
                ApplicationErrors.Validation("ingest.rawData.required", "Input payload is required.")));
        }

        return ValueTask.FromResult(Result<ResultProcessingContext>.Success(context));
    }
}