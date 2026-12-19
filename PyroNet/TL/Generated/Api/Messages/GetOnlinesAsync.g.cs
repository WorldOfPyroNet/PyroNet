using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IChatOnlines> GetOnlinesAsync(IInputPeer peer, CancellationToken ct = default)
    {
        var req = new MessagesGetOnlinesFunc
        {
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
