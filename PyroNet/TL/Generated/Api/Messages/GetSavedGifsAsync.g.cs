using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesSavedGifs> GetSavedGifsAsync(long hash, CancellationToken ct = default)
    {
        var req = new MessagesGetSavedGifsFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
