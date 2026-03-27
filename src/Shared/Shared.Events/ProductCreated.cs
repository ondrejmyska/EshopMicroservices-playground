namespace Shared.Events;

public record ProductCreated(Guid ProductId, decimal Price, DateTime CreatedAt);
