namespace MediMerge.Application.Features.Results.Queries;

using MediatR;
using MediMerge.Application.DTOs.Results;
using MediMerge.Application.Interfaces;
using MediMerge.Domain.Common;

public sealed record GetMedicalResultByIdQuery(Guid Id) : IRequest<Result<MedicalResultDto>>;

public sealed class GetMedicalResultByIdQueryHandler(IMedicalResultRepository repository)
    : IRequestHandler<GetMedicalResultByIdQuery, Result<MedicalResultDto>>
{
    public async Task<Result<MedicalResultDto>> Handle(
        GetMedicalResultByIdQuery request,
        CancellationToken cancellationToken)
    {
        MedicalResultDto? result = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (result is null)
        {
            return Result<MedicalResultDto>.Failure(
                ApplicationErrors.NotFound(
                    "results.notFound",
                    $"Medical result '{request.Id}' was not found."));
        }

        return Result<MedicalResultDto>.Success(result);
    }
}
