using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<bool> ReorderUsernamesAsync(IInputChannel channel, List<string> order, CancellationToken ct = default)
    {
        var req = new ChannelsReorderUsernamesFunc
        {
            Channel = channel,
            Order = order,
        };
        return _client.CallAsync(req, ct);
    }
}
