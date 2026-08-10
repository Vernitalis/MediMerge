namespace MediMerge.Application.ProcessingPipeline.Filters;

using MediMerge.Application.Interfaces;
using MediMerge.Domain.Common;
using MediMerge.Domain.Entities;

public sealed class NormalizeFilter(ILabAdapterFactory adapterFactory) : IPipe<ResultProcessingContext>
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

        Result<MedicalResult> adaptedResult = adapterFactory.Adapt(context.Input);
        if (adaptedResult.IsFailure)
        {
            ErrorContext error = adaptedResult.Error
                ?? ApplicationErrors.Unexpected("normalize.error.missing", "Adapter returned a failure without error context.");
            return ValueTask.FromResult(Result<ResultProcessingContext>.Failure(error));
        }

        if (adaptedResult.Value is null)
        {
            return ValueTask.FromResult(Result<ResultProcessingContext>.Failure(
                ApplicationErrors.Unexpected("normalize.empty", "Adapter returned empty normalized result.")));
        }

        context.SetResult(adaptedResult.Value);
        return ValueTask.FromResult(Result<ResultProcessingContext>.Success(context));
    }
}