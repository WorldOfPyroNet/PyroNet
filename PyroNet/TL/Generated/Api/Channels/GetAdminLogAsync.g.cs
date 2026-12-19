using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IChannelsAdminLogResults> GetAdminLogAsync(IInputChannel channel, string q, long maxId, long minId, int limit, IChannelAdminLogEventsFilter? eventsFilter = null, List<IInputUser>? admins = null, CancellationToken ct = default)
    {
        var req = new ChannelsGetAdminLogFunc
        {
            Channel = channel,
            Q = q,
            MaxId = maxId,
            MinId = minId,
            Limit = limit,
            EventsFilter = eventsFilter,
            Admins = admins,
        };
        return _client.CallAsync(req, ct);
    }
}
