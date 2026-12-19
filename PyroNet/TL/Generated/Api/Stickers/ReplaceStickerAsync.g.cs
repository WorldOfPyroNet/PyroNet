using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StickersApi
{
    public Task<IMessagesStickerSet> ReplaceStickerAsync(IInputDocument sticker, IInputStickerSetItem newSticker, CancellationToken ct = default)
    {
        var req = new StickersReplaceStickerFunc
        {
            Sticker = sticker,
            NewSticker = newSticker,
        };
        return _client.CallAsync(req, ct);
    }
}
