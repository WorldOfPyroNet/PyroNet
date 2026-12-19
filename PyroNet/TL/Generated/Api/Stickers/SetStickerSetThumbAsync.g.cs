using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StickersApi
{
    public Task<IMessagesStickerSet> SetStickerSetThumbAsync(IInputStickerSet stickerset, IInputDocument? thumb = null, long? thumbDocumentId = null, CancellationToken ct = default)
    {
        var req = new StickersSetStickerSetThumbFunc
        {
            Stickerset = stickerset,
            Thumb = thumb,
            ThumbDocumentId = thumbDocumentId,
        };
        return _client.CallAsync(req, ct);
    }
}
