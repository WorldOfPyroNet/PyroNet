using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesMessages> GetRichMessageAsync(IInputPeer peer, int id, CancellationToken ct = default)
    {
        var req = new MessagesGetRichMessageFunc
        {
            Peer = peer,
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
