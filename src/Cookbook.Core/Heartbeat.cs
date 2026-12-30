using Microsoft.Extensions.Hosting;

namespace Cookbook.Core;

/// <summary>What the background service tells the tools.</summary>
public sealed class ServiceState
{
    public bool Running { get; set; }
}

/// <summary>A background service: the smallest one that shows its start and stop.</summary>
public sealed class Heartbeat(ServiceState state) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        state.Running = true;
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        state.Running = false;
        return Task.CompletedTask;
    }
}
