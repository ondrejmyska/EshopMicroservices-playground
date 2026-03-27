using Microsoft.Extensions.Logging;
using OrderService.Domain;
using Shared.Events;

namespace OrderService.Application.Service;

public class UserReferenceService(IUserReferenceRepository referenceRepository, ILogger<UserReferenceService> logger)
    : IUserReferenceService
{
    public async Task ImportUsersAsync(UserCreated request)
    {
        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation("Importing user reference id: {Id}", request.UserId);
        }

        var domain = new UserReference(request.UserId, request.FirstName + " " + request.LastName, DateTime.UtcNow);

        await referenceRepository.UpsertUserReferenceAsync(domain);
    }
}