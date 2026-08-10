namespace MediMerge.Application.Interfaces;

using MediMerge.Domain.Common;
using MediMerge.Domain.Entities;

public interface ILabResultAdapter
{
    string Source { get; }
    Result<MedicalResult> Adapt(ILabAdapterData data);
}