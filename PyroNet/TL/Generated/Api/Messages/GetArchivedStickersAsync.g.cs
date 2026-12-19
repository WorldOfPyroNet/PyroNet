using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesArchivedStickers> GetArchivedStickersAsync(long offsetId, int limit, bool masks = false, bool emojis = false, CancellationToken ct = default)
    {
        var req = new MessagesGetArchivedStickersFunc
        {
            OffsetId = offsetId,
            Limit = limit,
            Masks = masks,
            Emojis = emojis,
        };
        return _client.CallAsync(req, ct);
    }
}
