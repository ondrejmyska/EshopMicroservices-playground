namespace Shared.Infrastructure;

public class OutboxEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime OccurredOn { get; set; } = DateTime.UtcNow;
    public string Type { get; set; } = null!;
    public string Data { get; set; } = null!;
    public bool Processed { get; set; } = false;
}