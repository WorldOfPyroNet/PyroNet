using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IMessagesChats> GetChannelsAsync(List<IInputChannel> id, CancellationToken ct = default)
    {
        var req = new ChannelsGetChannelsFunc
        {
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
