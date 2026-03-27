using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace UserService.API;

public class ReadinessCheck(ReadinessState readinessState) : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken)
    {
        return Task.FromResult(readinessState.IsReady ? HealthCheckResult.Healthy() : HealthCheckResult.Unhealthy());
    }
}