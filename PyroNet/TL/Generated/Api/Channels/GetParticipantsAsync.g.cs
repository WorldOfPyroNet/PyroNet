using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IChannelsChannelParticipants> GetParticipantsAsync(IInputChannel channel, IChannelParticipantsFilter filter, int offset, int limit, long hash, CancellationToken ct = default)
    {
        var req = new ChannelsGetParticipantsFunc
        {
            Channel = channel,
            Filter = filter,
            Offset = offset,
            Limit = limit,
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
