namespace MediMerge.Domain.Entities;

using MediMerge.Domain.Enums;
using MediMerge.Domain.Interfaces;

public sealed class MedicalResult : IBaseModel
{
    public Guid Id { get; private set; }
    public string PatientName { get; private set; } = "Unknown Patient";
    public string? TestName { get; private set; }
    public decimal? Result { get; private set; }
    public string? Scale { get; private set; }
    public ResultSeverity Severity { get; private set; } = ResultSeverity.Normal;

    private MedicalResult()
    {
    }

    public MedicalResult(string testName, decimal result, string scale, string? patientName = null)
    {
        Id = Guid.NewGuid();
        PatientName = NormalizePatientName(patientName);
        TestName = ValidateRequiredText(testName, nameof(testName));
        EnsureNonNegative(result, nameof(result));
        Result = result;
        Scale = ValidateRequiredText(scale, nameof(scale));
    }

    public void AssignPatientName(string? patientName)
    {
        PatientName = NormalizePatientName(patientName);
    }

    public void UpdateMeasurement(decimal result, string scale)
    {
        EnsureNonNegative(result, nameof(result));
        Result = result;
        Scale = ValidateRequiredText(scale, nameof(scale));
    }

    public void Reclassify(ResultSeverity severity)
    {
        Severity = severity;
    }

    private static string ValidateRequiredText(string value, string paramName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value cannot be null or whitespace.", paramName);
        }

        return value.Trim();
    }

    private static void EnsureNonNegative(decimal value, string paramName)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(paramName, value, "Medical result value cannot be negative.");
        }
    }

    private static string NormalizePatientName(string? patientName)
    {
        if (string.IsNullOrWhiteSpace(patientName))
        {
            return "Unknown Patient";
        }

        return patientName.Trim();
    }
}