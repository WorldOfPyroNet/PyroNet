using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IUpdates> ToggleSlowModeAsync(IInputChannel channel, int seconds, CancellationToken ct = default)
    {
        var req = new ChannelsToggleSlowModeFunc
        {
            Channel = channel,
            Seconds = seconds,
        };
        return _client.CallAsync(req, ct);
    }
}
