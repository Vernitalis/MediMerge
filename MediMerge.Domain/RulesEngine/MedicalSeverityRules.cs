namespace MediMerge.Domain.RulesEngine;

using MediMerge.Domain.Entities;
using MediMerge.Domain.Enums;
using MediMerge.Domain.Interfaces;

public static class MedicalSeverityRules
{
    public static IMedicalSeverityRule<MedicalResult> Default { get; } = BuildDefault();

    private static IMedicalSeverityRule<MedicalResult> BuildDefault()
    {
        return new FluentSeverityRuleBuilder<MedicalResult>()
            .When(result => IsGlucose(result) && GetValue(result) >= 180m, ResultSeverity.Critical)
            .When(result => IsGlucose(result) && GetValue(result) >= 126m, ResultSeverity.Warning)
            .Otherwise(ResultSeverity.Normal);
    }

    private static decimal GetValue(MedicalResult result)
    {
        return result.Result ?? decimal.MinValue;
    }

    private static bool IsGlucose(MedicalResult result)
    {
        return string.Equals(result.TestName, "Glukoza", StringComparison.OrdinalIgnoreCase);
    }

}
