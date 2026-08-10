namespace MediMerge.Application.Features.Results.Queries;

using MediatR;
using MediMerge.Application.DTOs.Results;
using MediMerge.Application.Interfaces;
using MediMerge.Domain.Common;

public sealed record GetDashboardResultsQuery : IRequest<Result<IReadOnlyList<PatientResultDashboardDto>>>;

public sealed class GetDashboardResultsQueryHandler(IMedicalResultRepository repository)
    : IRequestHandler<GetDashboardResultsQuery, Result<IReadOnlyList<PatientResultDashboardDto>>>
{
    public async Task<Result<IReadOnlyList<PatientResultDashboardDto>>> Handle(
        GetDashboardResultsQuery request,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<PatientResultDashboardDto> dashboard = await repository.GetDashboardAsync(cancellationToken);
        return Result<IReadOnlyList<PatientResultDashboardDto>>.Success(dashboard);
    }
}
