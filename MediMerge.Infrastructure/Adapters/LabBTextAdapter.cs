namespace MediMerge.Infrastructure.Adapters;

using System.Globalization;
using MediMerge.Application.Interfaces;
using MediMerge.Domain.Common;
using MediMerge.Domain.Entities;

public sealed class LabBTextAdapter : ILabResultAdapter
{
	private static readonly Dictionary<string, string> TestNameAliases = new(StringComparer.OrdinalIgnoreCase)
	{
		["Cukier"] = "Glukoza"
	};

	public string Source => "Lab_B";

	public Result<MedicalResult> Adapt(ILabAdapterData data)
	{
		if (data is null)
		{
			return Result<MedicalResult>.Failure(
				ApplicationErrors.Validation("labB.input.required", "Lab_B payload is required."));
		}

		Result<Dictionary<string, string>> segmentsResult = ParseSegments(data.RawData);
		if (segmentsResult.IsFailure)
		{
			ErrorContext error = segmentsResult.Error
				?? ApplicationErrors.Unexpected("labB.error.missing", "Lab_B parsing failed without error context.");
			return Result<MedicalResult>.Failure(error);
		}

		if (segmentsResult.Value is null)
		{
			return Result<MedicalResult>.Failure(
				ApplicationErrors.Unexpected("labB.parse.empty", "Lab_B payload could not be parsed."));
		}

		Dictionary<string, string> segments = segmentsResult.Value;
		Result<string> testNameResult = GetRequiredSegment(segments, "BADANIE");
		if (testNameResult.IsFailure)
		{
			ErrorContext error = testNameResult.Error
				?? ApplicationErrors.Unexpected("labB.segment.error.missing", "Missing BADANIE segment without error context.");
			return Result<MedicalResult>.Failure(error);
		}

		Result<string> unitResult = GetRequiredSegment(segments, "JEDNOSTKA");
		if (unitResult.IsFailure)
		{
			ErrorContext error = unitResult.Error
				?? ApplicationErrors.Unexpected("labB.segment.error.missing", "Missing JEDNOSTKA segment without error context.");
			return Result<MedicalResult>.Failure(error);
		}

		Result<string> rawResultValueResult = GetRequiredSegment(segments, "WYNIK");
		if (rawResultValueResult.IsFailure)
		{
			ErrorContext error = rawResultValueResult.Error
				?? ApplicationErrors.Unexpected("labB.segment.error.missing", "Missing WYNIK segment without error context.");
			return Result<MedicalResult>.Failure(error);
		}

		if (testNameResult.Value is null || unitResult.Value is null || rawResultValueResult.Value is null)
		{
			return Result<MedicalResult>.Failure(
				ApplicationErrors.Unexpected("labB.requiredSegment.empty", "Lab_B payload contains empty required values."));
		}

		segments.TryGetValue("PACJENT", out string? patientNameFromPayload);

		if (!decimal.TryParse(rawResultValueResult.Value, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal result))
		{
			return Result<MedicalResult>.Failure(
				ApplicationErrors.Validation("labB.result.invalid", "Lab_B payload contains invalid WYNIK value."));
		}

		if (result < 0)
		{
			return Result<MedicalResult>.Failure(
				ApplicationErrors.Validation("labB.result.negative", "Lab_B payload result cannot be negative."));
		}

		MedicalResult normalizedResult = new(
			NormalizeTestName(testNameResult.Value),
			result,
			unitResult.Value.Trim(),
			patientNameFromPayload ?? data.PatientName);

		return Result<MedicalResult>.Success(normalizedResult);
	}

	private static Result<Dictionary<string, string>> ParseSegments(string rawData)
	{
		if (string.IsNullOrWhiteSpace(rawData))
		{
			return Result<Dictionary<string, string>>.Failure(
				ApplicationErrors.Validation("labB.rawData.required", "Lab_B payload is empty."));
		}

		Dictionary<string, string> segments = new(StringComparer.OrdinalIgnoreCase);

		foreach (string segment in rawData.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
		{
			string[] keyValue = segment.Split(':', 2, StringSplitOptions.TrimEntries);

			if (keyValue.Length != 2 || string.IsNullOrWhiteSpace(keyValue[0]))
			{
				return Result<Dictionary<string, string>>.Failure(
					ApplicationErrors.Validation("labB.segment.invalid", "Lab_B payload segment has invalid format."));
			}

			segments[keyValue[0]] = keyValue[1];
		}

		return Result<Dictionary<string, string>>.Success(segments);
	}

	private static Result<string> GetRequiredSegment(IReadOnlyDictionary<string, string> segments, string key)
	{
		if (!segments.TryGetValue(key, out string? value) || string.IsNullOrWhiteSpace(value))
		{
			return Result<string>.Failure(
				ApplicationErrors.Validation(
					"labB.segment.required",
					$"Lab_B payload is missing required segment: {key}."));
		}

		return Result<string>.Success(value);
	}

	private static string NormalizeTestName(string rawName)
	{
		string trimmed = rawName.Trim();
		return TestNameAliases.TryGetValue(trimmed, out string? normalized)
			? normalized
			: trimmed;
	}
}
