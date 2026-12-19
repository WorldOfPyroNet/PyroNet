using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StickersApi
{
    public Task<bool> DeleteStickerSetAsync(IInputStickerSet stickerset, CancellationToken ct = default)
    {
        var req = new StickersDeleteStickerSetFunc
        {
            Stickerset = stickerset,
        };
        return _client.CallAsync(req, ct);
    }
}
