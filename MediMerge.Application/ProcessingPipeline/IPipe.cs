namespace MediMerge.Application.ProcessingPipeline;

using MediMerge.Domain.Common;

public interface IPipe<TContext> where TContext : notnull
{
	ValueTask<Result<TContext>> ProcessAsync(TContext context, CancellationToken cancellationToken = default);
}
