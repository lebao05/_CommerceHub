using BuildingBlocks.Core.Domain.Shared;
using BuildingBlocks.Core.Repositories;
using Customer.Application.Abstractions;
using MediatR;

namespace Customer.Application.Commands;

public sealed class UpdateNotificationSettingsCommandHandler(ICustomerRepository customers, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateNotificationSettingsCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(UpdateNotificationSettingsCommand request, CancellationToken token)
    {
        var profile = await customers.UpdateNotificationSettingsAsync(request.UserId, request.InitialName, request.Enabled, token);
        await unitOfWork.SaveChangesAsync(token);
        return Result<bool>.Success(profile.NotificationsEnabled);
    }
}
