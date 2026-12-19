using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesMyStickers> GetMyStickersAsync(long offsetId, int limit, CancellationToken ct = default)
    {
        var req = new MessagesGetMyStickersFunc
        {
            OffsetId = offsetId,
            Limit = limit,
        };
        return _client.CallAsync(req, ct);
    }
}
