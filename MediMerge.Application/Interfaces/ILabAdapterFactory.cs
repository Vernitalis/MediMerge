namespace MediMerge.Application.Interfaces;

using MediMerge.Domain.Common;
using MediMerge.Domain.Entities;

public interface ILabAdapterFactory
{
    Result<ILabResultAdapter> Create(string source);
    Result<MedicalResult> Adapt(ILabAdapterData data);
}