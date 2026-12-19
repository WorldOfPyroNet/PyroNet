using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ToggleStickerSetsAsync(List<IInputStickerSet> stickersets, bool uninstall = false, bool archive = false, bool unarchive = false, CancellationToken ct = default)
    {
        var req = new MessagesToggleStickerSetsFunc
        {
            Stickersets = stickersets,
            Uninstall = uninstall,
            Archive = archive,
            Unarchive = unarchive,
        };
        return _client.CallAsync(req, ct);
    }
}
