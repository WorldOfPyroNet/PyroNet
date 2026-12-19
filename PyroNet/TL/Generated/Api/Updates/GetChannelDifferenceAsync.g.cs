using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class UpdatesApi
{
    public Task<IUpdatesChannelDifference> GetChannelDifferenceAsync(IInputChannel channel, IChannelMessagesFilter filter, int pts, int limit, bool force = false, CancellationToken ct = default)
    {
        var req = new UpdatesGetChannelDifferenceFunc
        {
            Channel = channel,
            Filter = filter,
            Pts = pts,
            Limit = limit,
            Force = force,
        };
        return _client.CallAsync(req, ct);
    }
}
