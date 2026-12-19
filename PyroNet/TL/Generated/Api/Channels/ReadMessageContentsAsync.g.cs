using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<bool> ReadMessageContentsAsync(IInputChannel channel, List<int> id, CancellationToken ct = default)
    {
        var req = new ChannelsReadMessageContentsFunc
        {
            Channel = channel,
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
