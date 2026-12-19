using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<bool> DeactivateAllUsernamesAsync(IInputChannel channel, CancellationToken ct = default)
    {
        var req = new ChannelsDeactivateAllUsernamesFunc
        {
            Channel = channel,
        };
        return _client.CallAsync(req, ct);
    }
}
