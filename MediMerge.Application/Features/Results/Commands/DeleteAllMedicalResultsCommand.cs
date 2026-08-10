namespace MediMerge.Application.Features.Results.Commands;

using MediatR;
using MediMerge.Application.DTOs.Results;
using MediMerge.Application.Interfaces;
using MediMerge.Domain.Common;

public sealed record DeleteAllMedicalResultsCommand : IRequest<Result<DeleteAllResultsResponseDto>>;

public sealed class DeleteAllMedicalResultsCommandHandler(IMedicalResultRepository repository)
    : IRequestHandler<DeleteAllMedicalResultsCommand, Result<DeleteAllResultsResponseDto>>
{
    public async Task<Result<DeleteAllResultsResponseDto>> Handle(
        DeleteAllMedicalResultsCommand request,
        CancellationToken cancellationToken)
    {
        int deletedCount = await repository.DeleteAllAsync(cancellationToken);
        DeleteAllResultsResponseDto response = new(deletedCount);
        return Result<DeleteAllResultsResponseDto>.Success(response);
    }
}
