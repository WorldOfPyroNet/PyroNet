using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesFeaturedStickers> GetOldFeaturedStickersAsync(int offset, int limit, long hash, CancellationToken ct = default)
    {
        var req = new MessagesGetOldFeaturedStickersFunc
        {
            Offset = offset,
            Limit = limit,
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
