namespace MediMerge.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using MediMerge.Application.DTOs.Results;
using MediMerge.Application.Interfaces;
using MediMerge.Domain.Entities;
using MediMerge.Domain.Enums;

public sealed class MedicalResultRepository(MediMergeDbContext dbContext) : IMedicalResultRepository
{
	public async ValueTask SaveAsync(MedicalResult result, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(result);
		cancellationToken.ThrowIfCancellationRequested();

		dbContext.MedicalResults.Add(result);
		await dbContext.SaveChangesAsync(cancellationToken);
	}

	public async ValueTask<IReadOnlyList<MedicalResultDto>> GetAllAsync(
		CancellationToken cancellationToken = default)
	{
		cancellationToken.ThrowIfCancellationRequested();

		return await dbContext.MedicalResults
			.AsNoTracking()
			.OrderBy(result => result.TestName)
			.Select(result => new MedicalResultDto(
				result.Id,
				result.PatientName,
				result.TestName,
				result.Result,
				result.Scale,
				result.Severity))
			.ToListAsync(cancellationToken);
	}

	public async ValueTask<MedicalResultDto?> GetByIdAsync(
		Guid id,
		CancellationToken cancellationToken = default)
	{
		cancellationToken.ThrowIfCancellationRequested();

		return await dbContext.MedicalResults
			.AsNoTracking()
			.Where(result => result.Id == id)
			.Select(result => new MedicalResultDto(
				result.Id,
				result.PatientName,
				result.TestName,
				result.Result,
				result.Scale,
				result.Severity))
			.SingleOrDefaultAsync(cancellationToken);
	}

	public async ValueTask<IReadOnlyList<PatientResultDashboardDto>> GetDashboardAsync(
		CancellationToken cancellationToken = default)
	{
		cancellationToken.ThrowIfCancellationRequested();

		return await dbContext.MedicalResults
			.AsNoTracking()
			.OrderBy(result => result.TestName)
			.Select(result => new PatientResultDashboardDto(
				result.PatientName,
				$"{result.TestName}: {result.Result} {result.Scale}",
				result.Severity == ResultSeverity.Critical
					? "red"
					: result.Severity == ResultSeverity.Warning
						? "orange"
						: "green"))
			.ToListAsync(cancellationToken);
	}

		public async ValueTask<bool> DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
		{
			cancellationToken.ThrowIfCancellationRequested();

			MedicalResult? entity = await dbContext.MedicalResults
				.Where(result => result.Id == id)
				.SingleOrDefaultAsync(cancellationToken);

			if (entity is null)
			{
				return false;
			}

			dbContext.MedicalResults.Remove(entity);
			await dbContext.SaveChangesAsync(cancellationToken);
			return true;
		}

		public async ValueTask<int> DeleteAllAsync(CancellationToken cancellationToken = default)
		{
			cancellationToken.ThrowIfCancellationRequested();

			List<MedicalResult> entities = await dbContext.MedicalResults.ToListAsync(cancellationToken);
			if (entities.Count == 0)
			{
				return 0;
			}

			dbContext.MedicalResults.RemoveRange(entities);
			await dbContext.SaveChangesAsync(cancellationToken);
			return entities.Count;
		}
}
