using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesFavedStickers> GetFavedStickersAsync(long hash, CancellationToken ct = default)
    {
        var req = new MessagesGetFavedStickersFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
