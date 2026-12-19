using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<bool> ReadHistoryAsync(IInputChannel channel, int maxId, CancellationToken ct = default)
    {
        var req = new ChannelsReadHistoryFunc
        {
            Channel = channel,
            MaxId = maxId,
        };
        return _client.CallAsync(req, ct);
    }
}
