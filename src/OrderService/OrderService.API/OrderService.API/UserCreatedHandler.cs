using OrderService.Application.Service;
using Shared.Events;
using Shared.Infrastructure.Bus;

namespace OrderService.API;

public class UserCreatedHandler(IUserReferenceService referenceService) : IEventHandler<UserCreated>
{
    public async Task HandleAsync(UserCreated @event)
    {
        await referenceService.ImportUsersAsync(@event);
    }
}