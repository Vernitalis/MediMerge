namespace MediMerge.Application.ProcessingPipeline;

using MediMerge.Application.Interfaces;
using MediMerge.Application.ProcessingPipeline.Filters;
using MediMerge.Domain.Common;
using MediMerge.Domain.Entities;
using MediMerge.Domain.Interfaces;

public sealed class ResultProcessor(IEnumerable<IPipe<ResultProcessingContext>> pipes)
{
	private readonly IReadOnlyList<IPipe<ResultProcessingContext>> _pipes = [.. pipes];

	public async ValueTask<Result<ResultProcessingContext>> ProcessAsync(
		ILabAdapterData input,
		CancellationToken cancellationToken = default)
	{
		if (input is null)
		{
			return Result<ResultProcessingContext>.Failure(
				ApplicationErrors.Validation("pipeline.input.required", "Input payload is required."));
		}

		ResultProcessingContext context = new(input);

		foreach (IPipe<ResultProcessingContext> pipe in _pipes)
		{
			cancellationToken.ThrowIfCancellationRequested();

			Result<ResultProcessingContext> stepResult = await pipe.ProcessAsync(context, cancellationToken);
			if (stepResult.IsFailure)
			{
				return stepResult;
			}

			if (stepResult.Value is null)
			{
				return Result<ResultProcessingContext>.Failure(
					ApplicationErrors.Unexpected(
						"pipeline.step.empty",
						"Pipeline stage returned no context data."));
			}

			context = stepResult.Value;
		}

		return Result<ResultProcessingContext>.Success(context);
	}

	public static ResultProcessor CreateDefault(
		ILabAdapterFactory adapterFactory,
		IMedicalResultRepository repository,
		IMedicalRule<MedicalResult>? validationRule = null,
		IMedicalSeverityRule<MedicalResult>? severityRule = null)
	{
		ArgumentNullException.ThrowIfNull(adapterFactory);
		ArgumentNullException.ThrowIfNull(repository);

		IPipe<ResultProcessingContext>[] pipes =
		[
			new IngestFilter(),
			new NormalizeFilter(adapterFactory),
			new ValidationFilter(validationRule),
			new EvaluationFilter(severityRule),
		];

		return new ResultProcessor(pipes);
	}
}
