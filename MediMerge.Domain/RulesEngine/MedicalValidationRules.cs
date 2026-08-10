namespace MediMerge.Domain.RulesEngine;

using MediMerge.Domain.Entities;
using MediMerge.Domain.Interfaces;

public static class MedicalValidationRules
{
    public static IMedicalRule<MedicalResult> Default { get; } = BuildDefault();

    private static IMedicalRule<MedicalResult> BuildDefault()
    {
        return new FluentRuleBuilder<MedicalResult>()
            .AddFilter(new RequiredTestNameFilter())
            .AddFilter(new RequiredResultValueFilter())
            .AddFilter(new NonNegativeResultFilter())
            .AddFilter(new SupportedScaleFilter(["mg/dL", "mmol/l"]))
            .AddFilter(new GlucoseScaleConsistencyFilter());
    }
}