namespace MediMerge.Application.ProcessingPipeline;

using MediMerge.Application.Interfaces;
using MediMerge.Domain.Entities;
using MediMerge.Domain.Enums;

public sealed class ResultProcessingContext(ILabAdapterData input)
{
    public ILabAdapterData Input { get; } = input ?? throw new ArgumentNullException(nameof(input));
    public MedicalResult? Result { get; private set; }
    public bool IsValid { get; private set; } = true;
    public ResultSeverity Severity { get; private set; } = ResultSeverity.Normal;
    public bool IsPersisted { get; private set; }

    public void SetResult(MedicalResult result)
    {
        Result = result ?? throw new ArgumentNullException(nameof(result));
    }

    public void SetValidation(bool isValid)
    {
        IsValid = isValid;
    }

    public void SetSeverity(ResultSeverity severity)
    {
        Severity = severity;
    }

    public void MarkPersisted()
    {
        IsPersisted = true;
    }
}
