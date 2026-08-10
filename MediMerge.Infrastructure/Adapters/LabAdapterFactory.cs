namespace MediMerge.Infrastructure.Adapters;

using MediMerge.Application.Interfaces;
using MediMerge.Domain.Common;
using MediMerge.Domain.Entities;

public sealed class LabAdapterFactory(IEnumerable<ILabResultAdapter> adapters) : ILabAdapterFactory
{
	private readonly Dictionary<string, ILabResultAdapter> _adapterBySource = BuildAdapterMap(adapters);

	public Result<ILabResultAdapter> Create(string source)
	{
		if (string.IsNullOrWhiteSpace(source))
		{
			return Result<ILabResultAdapter>.Failure(
				ApplicationErrors.Validation("adapter.source.required", "Source cannot be null or whitespace."));
		}

		if (_adapterBySource.TryGetValue(source, out ILabResultAdapter? adapter))
		{
			return Result<ILabResultAdapter>.Success(adapter);
		}

		return Result<ILabResultAdapter>.Failure(
			ApplicationErrors.Validation(
				"adapter.source.unsupported",
				$"Adapter for source '{source}' is not registered."));
	}

	public Result<MedicalResult> Adapt(ILabAdapterData data)
	{
		if (data is null)
		{
			return Result<MedicalResult>.Failure(
				ApplicationErrors.Validation("adapter.input.required", "Adapter input data is required."));
		}

		Result<ILabResultAdapter> adapterResult = Create(data.Source);
		if (adapterResult.IsFailure)
		{
			ErrorContext error = adapterResult.Error
				?? ApplicationErrors.Unexpected("adapter.error.missing", "Adapter resolution failed without error context.");
			return Result<MedicalResult>.Failure(error);
		}

		if (adapterResult.Value is null)
		{
			return Result<MedicalResult>.Failure(
				ApplicationErrors.Unexpected("adapter.empty", "Adapter resolution returned no adapter instance."));
		}

		return adapterResult.Value.Adapt(data);
	}

	private static Dictionary<string, ILabResultAdapter> BuildAdapterMap(IEnumerable<ILabResultAdapter> adapters)
	{
		Dictionary<string, ILabResultAdapter> map = new(StringComparer.OrdinalIgnoreCase);

		if (adapters is null)
		{
			return map;
		}

		foreach (ILabResultAdapter adapter in adapters)
		{
			if (adapter is null || string.IsNullOrWhiteSpace(adapter.Source))
			{
				continue;
			}

			map[adapter.Source] = adapter;
		}

		return map;
	}
}
