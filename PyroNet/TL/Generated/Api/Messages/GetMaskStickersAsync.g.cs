using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesAllStickers> GetMaskStickersAsync(long hash, CancellationToken ct = default)
    {
        var req = new MessagesGetMaskStickersFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
