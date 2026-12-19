using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StickersApi
{
    public Task<IMessagesStickerSet> ChangeStickerPositionAsync(IInputDocument sticker, int position, CancellationToken ct = default)
    {
        var req = new StickersChangeStickerPositionFunc
        {
            Sticker = sticker,
            Position = position,
        };
        return _client.CallAsync(req, ct);
    }
}
