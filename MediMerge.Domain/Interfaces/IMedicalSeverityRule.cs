namespace MediMerge.Domain.Interfaces;

using MediMerge.Domain.Enums;

public interface IMedicalSeverityRule<T> where T : IBaseModel
{
    ResultSeverity Evaluate(T entity);
}
