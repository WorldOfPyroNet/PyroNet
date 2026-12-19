using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> SetChatWallPaperAsync(IInputPeer peer, bool forBoth = false, bool revert = false, IInputWallPaper? wallpaper = null, IWallPaperSettings? settings = null, int? id = null, CancellationToken ct = default)
    {
        var req = new MessagesSetChatWallPaperFunc
        {
            Peer = peer,
            ForBoth = forBoth,
            Revert = revert,
            Wallpaper = wallpaper,
            Settings = settings,
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
