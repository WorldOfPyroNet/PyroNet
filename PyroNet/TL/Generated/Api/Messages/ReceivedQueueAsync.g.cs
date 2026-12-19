using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<List<long>> ReceivedQueueAsync(int maxQts, CancellationToken ct = default)
    {
        var req = new MessagesReceivedQueueFunc
        {
            MaxQts = maxQts,
        };
        return _client.CallAsync(req, ct);
    }
}
