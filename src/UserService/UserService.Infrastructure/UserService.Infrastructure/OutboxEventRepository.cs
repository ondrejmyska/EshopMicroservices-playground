using Shared.Infrastructure.Repository;

namespace UserService.Infrastructure;

public class OutboxEventRepository(UserServiceDbContext dbContext)
    : OutboxEventRepositoryBase<UserServiceDbContext>(dbContext);
