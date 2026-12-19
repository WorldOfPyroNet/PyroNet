using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesMessages> GetSavedHistoryAsync(IInputPeer peer, int offsetId, int offsetDate, int addOffset, int limit, int maxId, int minId, long hash, IInputPeer? parentPeer = null, CancellationToken ct = default)
    {
        var req = new MessagesGetSavedHistoryFunc
        {
            Peer = peer,
            OffsetId = offsetId,
            OffsetDate = offsetDate,
            AddOffset = addOffset,
            Limit = limit,
            MaxId = maxId,
            MinId = minId,
            Hash = hash,
            ParentPeer = parentPeer,
        };
        return _client.CallAsync(req, ct);
    }
}
