namespace MediMerge.Application.Features.Results.Queries;

using MediatR;
using MediMerge.Application.DTOs.Results;
using MediMerge.Application.Interfaces;
using MediMerge.Domain.Common;

public sealed record GetAllMedicalResultsQuery : IRequest<Result<IReadOnlyList<MedicalResultDto>>>;

public sealed class GetAllMedicalResultsQueryHandler(IMedicalResultRepository repository)
    : IRequestHandler<GetAllMedicalResultsQuery, Result<IReadOnlyList<MedicalResultDto>>>
{
    public async Task<Result<IReadOnlyList<MedicalResultDto>>> Handle(
        GetAllMedicalResultsQuery request,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<MedicalResultDto> results = await repository.GetAllAsync(cancellationToken);
        return Result<IReadOnlyList<MedicalResultDto>>.Success(results);
    }
}
