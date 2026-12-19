using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StickersApi
{
    public Task<IMessagesStickerSet> RemoveStickerFromSetAsync(IInputDocument sticker, CancellationToken ct = default)
    {
        var req = new StickersRemoveStickerFromSetFunc
        {
            Sticker = sticker,
        };
        return _client.CallAsync(req, ct);
    }
}
