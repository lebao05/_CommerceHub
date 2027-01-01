using BuildingBlocks.Core.Domain.Shared;
using BuildingBlocks.Core.Repositories;
using Customer.Application.Abstractions;
using Customer.Domain;
using MediatR;

namespace Customer.Application.Queries;

public sealed class GetNotificationSettingsQueryHandler(ICustomerRepository customers, IUnitOfWork unitOfWork)
    : IRequestHandler<GetNotificationSettingsQuery, Result<bool>>
{
    public async Task<Result<bool>> Handle(GetNotificationSettingsQuery request, CancellationToken token)
    {
        var profile = await customers.GetOrCreateProfileAsync(request.UserId, request.InitialName, token);
        await unitOfWork.SaveChangesAsync(token);
        return Result<bool>.Success(profile.NotificationsEnabled);
    }
}
