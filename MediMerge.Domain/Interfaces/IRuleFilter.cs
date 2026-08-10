namespace MediMerge.Domain.Interfaces;

public interface IRuleFilter<T> where T : IBaseModel
{
    bool Process(T entity);
}