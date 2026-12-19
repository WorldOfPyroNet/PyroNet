using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StickersApi
{
    public Task<IMessagesStickerSet> AddStickerToSetAsync(IInputStickerSet stickerset, IInputStickerSetItem sticker, CancellationToken ct = default)
    {
        var req = new StickersAddStickerToSetFunc
        {
            Stickerset = stickerset,
            Sticker = sticker,
        };
        return _client.CallAsync(req, ct);
    }
}
