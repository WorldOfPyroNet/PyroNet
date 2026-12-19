using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IMessagesInactiveChats> GetInactiveChannelsAsync(CancellationToken ct = default)
    {
        var req = new ChannelsGetInactiveChannelsFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
