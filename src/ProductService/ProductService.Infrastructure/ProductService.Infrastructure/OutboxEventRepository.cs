using Shared.Infrastructure.Repository;

namespace ProductService.Infrastructure;

public class OutboxEventRepository(ProductServiceDbContext dbContext)
    : OutboxEventRepositoryBase<ProductServiceDbContext>(dbContext);
