using BuildingBlocks.Core.CQRS;
using BuildingBlocks.Infrastructure.EfCore;
using MediatR;

namespace Order.Infrastructure.Behaviors;

public sealed class OrderTransactionBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull, IRequest<TResponse>
    where TResponse : notnull
{
    private readonly IDbFacadeResolver _dbFacadeResolver;

    public OrderTransactionBehavior(IDbFacadeResolver dbFacadeResolver)
    {
        _dbFacadeResolver = dbFacadeResolver;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        CancellationToken cancellationToken,
        RequestHandlerDelegate<TResponse> next)
    {
        if (request is not ITxRequest)
        {
            return await next();
        }

        var strategy = _dbFacadeResolver.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(
            request,
            async (_, _, token) =>
            {
                await using var transaction = await _dbFacadeResolver.Database
                    .BeginTransactionAsync(token);

                var response = await next();
                await transaction.CommitAsync(token);
                return response;
            },
            verifySucceeded: null,
            cancellationToken: cancellationToken);
    }
}
