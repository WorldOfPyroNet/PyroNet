using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<bool> SetMainProfileTabAsync(IInputChannel channel, IProfileTab tab, CancellationToken ct = default)
    {
        var req = new ChannelsSetMainProfileTabFunc
        {
            Channel = channel,
            Tab = tab,
        };
        return _client.CallAsync(req, ct);
    }
}
