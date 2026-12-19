using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IUpdates> DeleteHistoryAsync(IInputChannel channel, int maxId, bool forEveryone = false, CancellationToken ct = default)
    {
        var req = new ChannelsDeleteHistoryFunc
        {
            Channel = channel,
            MaxId = maxId,
            ForEveryone = forEveryone,
        };
        return _client.CallAsync(req, ct);
    }
}
