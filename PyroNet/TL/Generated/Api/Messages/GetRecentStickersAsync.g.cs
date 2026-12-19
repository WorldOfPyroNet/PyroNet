using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesRecentStickers> GetRecentStickersAsync(long hash, bool attached = false, CancellationToken ct = default)
    {
        var req = new MessagesGetRecentStickersFunc
        {
            Hash = hash,
            Attached = attached,
        };
        return _client.CallAsync(req, ct);
    }
}
