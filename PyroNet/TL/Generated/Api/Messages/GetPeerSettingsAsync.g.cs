using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesPeerSettings> GetPeerSettingsAsync(IInputPeer peer, CancellationToken ct = default)
    {
        var req = new MessagesGetPeerSettingsFunc
        {
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
