using Shared.Infrastructure.Repository;

namespace OrderService.Infrastructure;

public class OutboxEventRepository(OrderServiceDbContext dbContext)
    : OutboxEventRepositoryBase<OrderServiceDbContext>(dbContext);
