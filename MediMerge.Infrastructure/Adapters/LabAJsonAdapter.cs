namespace MediMerge.Infrastructure.Adapters;

using System.Globalization;
using System.Text;
using System.Text.Json;
using MediMerge.Application.Interfaces;
using MediMerge.Domain.Common;
using MediMerge.Domain.Entities;

public sealed class LabAJsonAdapter : ILabResultAdapter
{
	public string Source => "Lab_A";

	public Result<MedicalResult> Adapt(ILabAdapterData data)
	{
		if (data is null)
		{
			return Result<MedicalResult>.Failure(
				ApplicationErrors.Validation("labA.input.required", "Lab_A payload is required."));
		}

		Result<LabAInput> parsedPayloadResult = ParsePayload(data.RawData);
		if (parsedPayloadResult.IsFailure)
		{
			ErrorContext error = parsedPayloadResult.Error
				?? ApplicationErrors.Unexpected("labA.error.missing", "Lab_A parsing failed without error context.");
			return Result<MedicalResult>.Failure(error);
		}

		if (parsedPayloadResult.Value is null)
		{
			return Result<MedicalResult>.Failure(
				ApplicationErrors.Unexpected("labA.parse.empty", "Lab_A payload could not be parsed."));
		}

		LabAInput payload = parsedPayloadResult.Value;

		if (string.IsNullOrWhiteSpace(payload.TestName))
		{
			return Result<MedicalResult>.Failure(
				ApplicationErrors.Validation("labA.testName.required", "Lab_A payload is missing test_name."));
		}

		if (string.IsNullOrWhiteSpace(payload.Scale))
		{
			return Result<MedicalResult>.Failure(
				ApplicationErrors.Validation("labA.scale.required", "Lab_A payload is missing scale."));
		}

		if (payload.Result < 0)
		{
			return Result<MedicalResult>.Failure(
				ApplicationErrors.Validation("labA.result.negative", "Lab_A payload result cannot be negative."));
		}

		MedicalResult normalizedResult = new(
			payload.TestName.Trim(),
			payload.Result,
			payload.Scale.Trim(),
			payload.PatientName ?? data.PatientName);

		return Result<MedicalResult>.Success(normalizedResult);
	}

	private static Result<LabAInput> ParsePayload(string rawData)
	{
		if (string.IsNullOrWhiteSpace(rawData))
		{
			return Result<LabAInput>.Failure(
				ApplicationErrors.Validation("labA.rawData.required", "Lab_A payload is empty."));
		}

		byte[] rawUtf8 = Encoding.UTF8.GetBytes(rawData);
		Utf8JsonReader reader = new(
			rawUtf8,
			new JsonReaderOptions
			{
				AllowTrailingCommas = true,
				CommentHandling = JsonCommentHandling.Skip
			});

		if (!JsonDocument.TryParseValue(ref reader, out JsonDocument? document) || document is null)
		{
			return Result<LabAInput>.Failure(
				ApplicationErrors.Validation("labA.invalidJson", "Lab_A payload is not a valid JSON document."));
		}

		using (document)
		{
			if (document.RootElement.ValueKind != JsonValueKind.Object)
			{
				return Result<LabAInput>.Failure(
					ApplicationErrors.Validation("labA.invalidFormat", "Lab_A payload must be a JSON object."));
			}

			if (!TryGetPropertyIgnoreCase(document.RootElement, "test_name", out JsonElement testNameElement) ||
				!TryReadString(testNameElement, out string? testName) ||
				string.IsNullOrWhiteSpace(testName))
			{
				return Result<LabAInput>.Failure(
					ApplicationErrors.Validation("labA.testName.required", "Lab_A payload is missing test_name."));
			}

			if (!TryGetPropertyIgnoreCase(document.RootElement, "result", out JsonElement resultElement) ||
				!TryReadDecimal(resultElement, out decimal result))
			{
				return Result<LabAInput>.Failure(
					ApplicationErrors.Validation("labA.result.required", "Lab_A payload contains invalid result value."));
			}

			if (!TryGetPropertyIgnoreCase(document.RootElement, "scale", out JsonElement scaleElement) ||
				!TryReadString(scaleElement, out string? scale) ||
				string.IsNullOrWhiteSpace(scale))
			{
				return Result<LabAInput>.Failure(
					ApplicationErrors.Validation("labA.scale.required", "Lab_A payload is missing scale."));
			}

			string? patientName = null;
			if (TryGetPropertyIgnoreCase(document.RootElement, "patient_name", out JsonElement patientElement))
			{
				if (TryReadString(patientElement, out string? parsedPatientName))
				{
					patientName = parsedPatientName;
				}
			}

			return Result<LabAInput>.Success(new LabAInput(testName, result, scale, patientName));
		}
	}

	private static bool TryGetPropertyIgnoreCase(JsonElement jsonObject, string propertyName, out JsonElement value)
	{
		foreach (JsonProperty property in jsonObject.EnumerateObject())
		{
			if (property.Name.Equals(propertyName, StringComparison.OrdinalIgnoreCase))
			{
				value = property.Value;
				return true;
			}
		}

		value = default;
		return false;
	}

	private static bool TryReadString(JsonElement element, out string? value)
	{
		if (element.ValueKind == JsonValueKind.String)
		{
			value = element.GetString();
			return true;
		}

		if (element.ValueKind == JsonValueKind.Null)
		{
			value = null;
			return true;
		}

		value = null;
		return false;
	}

	private static bool TryReadDecimal(JsonElement element, out decimal value)
	{
		if (element.ValueKind == JsonValueKind.Number)
		{
			return element.TryGetDecimal(out value);
		}

		if (element.ValueKind == JsonValueKind.String)
		{
			string? numericText = element.GetString();
			if (!string.IsNullOrWhiteSpace(numericText))
			{
				return decimal.TryParse(
					numericText,
					NumberStyles.Number,
					CultureInfo.InvariantCulture,
					out value);
			}
		}

		value = 0;
		return false;
	}

	private sealed record LabAInput(string TestName, decimal Result, string Scale, string? PatientName);
}
