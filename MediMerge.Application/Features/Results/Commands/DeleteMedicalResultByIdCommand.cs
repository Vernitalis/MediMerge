namespace MediMerge.Application.Features.Results.Commands;

using MediatR;
using MediMerge.Application.Interfaces;
using MediMerge.Domain.Common;

public sealed record DeleteMedicalResultByIdCommand(Guid Id) : IRequest<Result<bool>>;

public sealed class DeleteMedicalResultByIdCommandHandler(IMedicalResultRepository repository)
    : IRequestHandler<DeleteMedicalResultByIdCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(
        DeleteMedicalResultByIdCommand request,
        CancellationToken cancellationToken)
    {
        bool deleted = await repository.DeleteByIdAsync(request.Id, cancellationToken);
        if (!deleted)
        {
            return Result<bool>.Failure(
                ApplicationErrors.NotFound(
                    "results.notFound",
                    $"Medical result '{request.Id}' was not found."));
        }

        return Result<bool>.Success(true);
    }
}
