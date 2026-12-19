using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChannelsApi
{
    public Task<IMessagesChats> GetLeftChannelsAsync(int offset, CancellationToken ct = default)
    {
        var req = new ChannelsGetLeftChannelsFunc
        {
            Offset = offset,
        };
        return _client.CallAsync(req, ct);
    }
}
