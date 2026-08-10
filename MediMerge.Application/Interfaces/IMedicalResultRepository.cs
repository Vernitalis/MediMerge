namespace MediMerge.Application.Interfaces;

using MediMerge.Application.DTOs.Results;
using MediMerge.Domain.Entities;

public interface IMedicalResultRepository
{
    ValueTask SaveAsync(MedicalResult result, CancellationToken cancellationToken = default);
    ValueTask<IReadOnlyList<MedicalResultDto>> GetAllAsync(CancellationToken cancellationToken = default);
    ValueTask<MedicalResultDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    ValueTask<IReadOnlyList<PatientResultDashboardDto>> GetDashboardAsync(CancellationToken cancellationToken = default);
    ValueTask<bool> DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default);
    ValueTask<int> DeleteAllAsync(CancellationToken cancellationToken = default);
}