using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> SetChatThemeAsync(IInputPeer peer, IInputChatTheme theme, CancellationToken ct = default)
    {
        var req = new MessagesSetChatThemeFunc
        {
            Peer = peer,
            Theme = theme,
        };
        return _client.CallAsync(req, ct);
    }
}
