using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StickersApi
{
    public Task<IMessagesStickerSet> RenameStickerSetAsync(IInputStickerSet stickerset, string title, CancellationToken ct = default)
    {
        var req = new StickersRenameStickerSetFunc
        {
            Stickerset = stickerset,
            Title = title,
        };
        return _client.CallAsync(req, ct);
    }
}
