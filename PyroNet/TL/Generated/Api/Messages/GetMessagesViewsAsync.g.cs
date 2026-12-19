using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesMessageViews> GetMessagesViewsAsync(IInputPeer peer, List<int> id, bool increment, CancellationToken ct = default)
    {
        var req = new MessagesGetMessagesViewsFunc
        {
            Peer = peer,
            Id = id,
            Increment = increment,
        };
        return _client.CallAsync(req, ct);
    }
}
