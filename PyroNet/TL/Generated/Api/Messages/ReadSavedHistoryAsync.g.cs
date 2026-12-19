using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> ReadSavedHistoryAsync(IInputPeer parentPeer, IInputPeer peer, int maxId, CancellationToken ct = default)
    {
        var req = new MessagesReadSavedHistoryFunc
        {
            ParentPeer = parentPeer,
            Peer = peer,
            MaxId = maxId,
        };
        return _client.CallAsync(req, ct);
    }
}
