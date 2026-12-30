using System.Diagnostics;
using MediatR;
using BuildingBlocks.Core.Domain.Shared;
using BuildingBlocks.Core.Repositories;
using Microsoft.EntityFrameworkCore;
using Npgsql;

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
        try
        {
            var response = await next();
            if (response is Result { IsFailure: true }) return response;

            await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return response;
        }
        catch (DbUpdateConcurrencyException) when (typeof(TResponse) == typeof(Result))
        {
            return (TResponse)(object)Result.Failure(new Error("Persistence.Conflict", "The data changed concurrently. Retry the request."));
        }
        catch (DbUpdateException exception) when (typeof(TResponse) == typeof(Result) &&
            exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return (TResponse)(object)Result.Failure(new Error("Persistence.Conflict", "The data conflicts with a concurrent change."));
        }
    }
}
