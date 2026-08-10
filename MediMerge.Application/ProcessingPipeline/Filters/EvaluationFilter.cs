namespace MediMerge.Application.ProcessingPipeline.Filters;

using MediMerge.Domain.Common;
using MediMerge.Domain.Entities;
using MediMerge.Domain.Enums;
using MediMerge.Domain.Interfaces;
using MediMerge.Domain.RulesEngine;

public sealed class EvaluationFilter(IMedicalSeverityRule<MedicalResult>? severityRule = null) : IPipe<ResultProcessingContext>
{
	private readonly IMedicalSeverityRule<MedicalResult> _severityRule = severityRule ?? MedicalSeverityRules.Default;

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
					"evaluation.missingResult",
					"Evaluation stage requires normalized MedicalResult.")));
		}

		ResultSeverity severity = !context.IsValid
			? ResultSeverity.Critical
			: _severityRule.Evaluate(context.Result);

		context.Result.Reclassify(severity);
		context.SetSeverity(severity);
		return ValueTask.FromResult(Result<ResultProcessingContext>.Success(context));
	}
}
