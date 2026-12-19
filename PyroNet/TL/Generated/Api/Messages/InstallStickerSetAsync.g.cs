using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesStickerSetInstallResult> InstallStickerSetAsync(IInputStickerSet stickerset, bool archived, CancellationToken ct = default)
    {
        var req = new MessagesInstallStickerSetFunc
        {
            Stickerset = stickerset,
            Archived = archived,
        };
        return _client.CallAsync(req, ct);
    }
}
