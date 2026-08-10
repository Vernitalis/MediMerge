namespace MediMerge.Domain.Interfaces;

public interface IMedicalRule<T> where T : IBaseModel
{
    bool Validate(T entity);
}