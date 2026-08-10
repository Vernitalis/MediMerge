namespace MediMerge.Domain.RulesEngine;

using MediMerge.Domain.Interfaces;

public sealed class FluentRuleBuilder<T> : IMedicalRule<T> where T : IBaseModel
{
    private readonly List<IRuleFilter<T>> _filters = [];

    public FluentRuleBuilder<T> AddFilter(IRuleFilter<T> filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        _filters.Add(filter);
        return this;
    }

    public bool Validate(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return _filters.All(filter => filter.Process(entity));
    }
}