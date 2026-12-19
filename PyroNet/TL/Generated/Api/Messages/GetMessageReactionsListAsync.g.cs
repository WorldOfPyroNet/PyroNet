using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesMessageReactionsList> GetMessageReactionsListAsync(IInputPeer peer, int id, int limit, IReaction? reaction = null, string? offset = null, CancellationToken ct = default)
    {
        var req = new MessagesGetMessageReactionsListFunc
        {
            Peer = peer,
            Id = id,
            Limit = limit,
            Reaction = reaction,
            Offset = offset,
        };
        return _client.CallAsync(req, ct);
    }
}
