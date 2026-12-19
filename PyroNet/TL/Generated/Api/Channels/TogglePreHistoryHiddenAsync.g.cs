using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IUpdates> TogglePreHistoryHiddenAsync(IInputChannel channel, bool enabled, CancellationToken ct = default)
    {
        var req = new ChannelsTogglePreHistoryHiddenFunc
        {
            Channel = channel,
            Enabled = enabled,
        };
        return _client.CallAsync(req, ct);
    }
}
