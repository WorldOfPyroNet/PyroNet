using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesMessageEditData> GetMessageEditDataAsync(IInputPeer peer, int id, CancellationToken ct = default)
    {
        var req = new MessagesGetMessageEditDataFunc
        {
            Peer = peer,
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
