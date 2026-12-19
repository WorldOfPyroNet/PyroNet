using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<List<IMessagesSearchCounter>> GetSearchCountersAsync(IInputPeer peer, List<IMessagesFilter> filters, IInputPeer? savedPeerId = null, int? topMsgId = null, CancellationToken ct = default)
    {
        var req = new MessagesGetSearchCountersFunc
        {
            Peer = peer,
            Filters = filters,
            SavedPeerId = savedPeerId,
            TopMsgId = topMsgId,
        };
        return _client.CallAsync(req, ct);
    }
}
