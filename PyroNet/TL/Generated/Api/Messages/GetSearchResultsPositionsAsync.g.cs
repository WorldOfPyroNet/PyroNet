using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesSearchResultsPositions> GetSearchResultsPositionsAsync(IInputPeer peer, IMessagesFilter filter, int offsetId, int limit, IInputPeer? savedPeerId = null, CancellationToken ct = default)
    {
        var req = new MessagesGetSearchResultsPositionsFunc
        {
            Peer = peer,
            Filter = filter,
            OffsetId = offsetId,
            Limit = limit,
            SavedPeerId = savedPeerId,
        };
        return _client.CallAsync(req, ct);
    }
}
