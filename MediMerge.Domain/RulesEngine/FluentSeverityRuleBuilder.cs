namespace MediMerge.Domain.RulesEngine;

using MediMerge.Domain.Enums;
using MediMerge.Domain.Interfaces;

public sealed class FluentSeverityRuleBuilder<T> : IMedicalSeverityRule<T> where T : IBaseModel
{
    private readonly List<(Predicate<T> Condition, ResultSeverity Severity)> _rules = [];
    private ResultSeverity _fallbackSeverity = ResultSeverity.Normal;

    public FluentSeverityRuleBuilder<T> When(Predicate<T> condition, ResultSeverity severity)
    {
        ArgumentNullException.ThrowIfNull(condition);
        _rules.Add((condition, severity));
        return this;
    }

    public FluentSeverityRuleBuilder<T> Otherwise(ResultSeverity severity)
    {
        _fallbackSeverity = severity;
        return this;
    }

    public ResultSeverity Evaluate(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        foreach ((Predicate<T> condition, ResultSeverity severity) in _rules)
        {
            if (condition(entity))
            {
                return severity;
            }
        }

        return _fallbackSeverity;
    }
}
