using Shared.Events;

namespace OrderService.Application.Service;

public interface IUserReferenceService
{
    Task ImportUsersAsync(UserCreated request);
}