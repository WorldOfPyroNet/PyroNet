using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesStickerSet> GetStickerSetAsync(IInputStickerSet stickerset, int hash, CancellationToken ct = default)
    {
        var req = new MessagesGetStickerSetFunc
        {
            Stickerset = stickerset,
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
