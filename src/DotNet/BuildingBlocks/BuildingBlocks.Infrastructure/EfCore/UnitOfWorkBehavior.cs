using System.Diagnostics;
using MediatR;
using BuildingBlocks.Core.Domain.Shared;
using BuildingBlocks.Core.Repositories;

namespace BuildingBlocks.Infrastructure.EfCore;

[DebuggerStepThrough]
public sealed class UnitOfWorkBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull, IRequest<TResponse>
    where TResponse : notnull
{
    private readonly IUnitOfWork _unitOfWork;

    public UnitOfWorkBehavior(IUnitOfWork unitOfWork) =>
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));

    public async Task<TResponse> Handle(
        TRequest request,
        CancellationToken cancellationToken,
        RequestHandlerDelegate<TResponse> next)
    {
        var response = await next();
        if (response is Result { IsFailure: true }) return response;

        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return response;
    }
}
