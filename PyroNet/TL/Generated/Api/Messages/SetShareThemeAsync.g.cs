using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> SetShareThemeAsync(IInputPeer peer, IShareTheme theme, CancellationToken ct = default)
    {
        var req = new MessagesSetShareThemeFunc
        {
            Peer = peer,
            Theme = theme,
        };
        return _client.CallAsync(req, ct);
    }
}
