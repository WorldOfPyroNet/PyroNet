using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> UninstallStickerSetAsync(IInputStickerSet stickerset, CancellationToken ct = default)
    {
        var req = new MessagesUninstallStickerSetFunc
        {
            Stickerset = stickerset,
        };
        return _client.CallAsync(req, ct);
    }
}
