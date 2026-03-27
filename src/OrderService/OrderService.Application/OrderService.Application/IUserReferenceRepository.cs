using OrderService.Domain;

namespace OrderService.Application;

public interface IUserReferenceRepository
{
    Task<UserReference?> GetUserReferenceAsync(Guid userId);

    Task UpsertUserReferenceAsync(UserReference userReference);
}