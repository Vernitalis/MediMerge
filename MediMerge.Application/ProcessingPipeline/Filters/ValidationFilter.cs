namespace MediMerge.Application.ProcessingPipeline.Filters;

using MediMerge.Domain.Common;
using MediMerge.Domain.Entities;
using MediMerge.Domain.Interfaces;
using MediMerge.Domain.RulesEngine;

public sealed class ValidationFilter(IMedicalRule<MedicalResult>? rule = null) : IPipe<ResultProcessingContext>
{
	private readonly IMedicalRule<MedicalResult> _rule = rule ?? MedicalValidationRules.Default;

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

		if (context.Result is null)
		{
			return ValueTask.FromResult(Result<ResultProcessingContext>.Failure(
				ApplicationErrors.Unexpected(
					"validation.missingResult",
					"Validation stage requires normalized MedicalResult.")));
		}

		context.SetValidation(_rule.Validate(context.Result));
		return ValueTask.FromResult(Result<ResultProcessingContext>.Success(context));
	}
}
