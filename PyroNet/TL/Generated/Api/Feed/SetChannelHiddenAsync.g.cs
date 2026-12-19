using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class FeedApi
{
    public Task<bool> SetChannelHiddenAsync(IInputChannel channel, bool hidden, CancellationToken ct = default)
    {
        var req = new FeedSetChannelHiddenFunc
        {
            Channel = channel,
            Hidden = hidden,
        };
        return _client.CallAsync(req, ct);
    }
}
