namespace MediMerge.Domain.RulesEngine;

using MediMerge.Domain.Entities;
using MediMerge.Domain.Interfaces;

public sealed class RequiredTestNameFilter : IRuleFilter<MedicalResult>
{
    public bool Process(MedicalResult entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return !string.IsNullOrWhiteSpace(entity.TestName);
    }
}

public sealed class RequiredResultValueFilter : IRuleFilter<MedicalResult>
{
    public bool Process(MedicalResult entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return entity.Result.HasValue;
    }
}

public sealed class NonNegativeResultFilter : IRuleFilter<MedicalResult>
{
    public bool Process(MedicalResult entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return entity.Result is >= 0;
    }
}

public sealed class SupportedScaleFilter : IRuleFilter<MedicalResult>
{
    private readonly HashSet<string> _supportedScales;

    public SupportedScaleFilter(IEnumerable<string> supportedScales)
    {
        ArgumentNullException.ThrowIfNull(supportedScales);

        _supportedScales = new(
            supportedScales
                .Where(static scale => !string.IsNullOrWhiteSpace(scale))
                .Select(static scale => scale.Trim()),
            StringComparer.OrdinalIgnoreCase);
    }

    public bool Process(MedicalResult entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return !string.IsNullOrWhiteSpace(entity.Scale) && _supportedScales.Contains(entity.Scale);
    }
}

public sealed class GlucoseScaleConsistencyFilter : IRuleFilter<MedicalResult>
{
    public bool Process(MedicalResult entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return !string.Equals(entity.TestName, "Glukoza", StringComparison.OrdinalIgnoreCase)
            || string.Equals(entity.Scale, "mg/dL", StringComparison.OrdinalIgnoreCase)
            || string.Equals(entity.Scale, "mmol/l", StringComparison.OrdinalIgnoreCase);
    }
}