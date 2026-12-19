using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StickersApi
{
    public Task<IMessagesStickerSet> ChangeStickerAsync(IInputDocument sticker, string? emoji = null, IMaskCoords? maskCoords = null, string? keywords = null, CancellationToken ct = default)
    {
        var req = new StickersChangeStickerFunc
        {
            Sticker = sticker,
            Emoji = emoji,
            MaskCoords = maskCoords,
            Keywords = keywords,
        };
        return _client.CallAsync(req, ct);
    }
}
