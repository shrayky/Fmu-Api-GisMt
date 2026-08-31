using Domain.GisMt.Interfaces;
using Domain.GisMt.Models;
using Microsoft.Extensions.DependencyInjection;
using Shared.Attributes;
using System.Threading.Channels;

namespace Application.GisMt;

/// <summary>
/// Очередь заданий операций ГИС МТ на Channel.
/// </summary>
[AutoRegisterService(ServiceLifetime.Singleton)]
public class GisMtOperationQueue : IGisMtOperationQueue
{
    private readonly Channel<GisMtOperationJob> _channel = Channel.CreateUnbounded<GisMtOperationJob>(
        new UnboundedChannelOptions
        {
            SingleReader = true,
            SingleWriter = false
        });

    public ValueTask Enqueue(GisMtOperationJob job, CancellationToken cancellationToken = default)
        => _channel.Writer.WriteAsync(job, cancellationToken);

    public IAsyncEnumerable<GisMtOperationJob> ReadAllAsync(CancellationToken cancellationToken)
        => _channel.Reader.ReadAllAsync(cancellationToken);
}
