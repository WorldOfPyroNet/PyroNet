using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<IStoriesStoryReactionsList> GetStoryReactionsListAsync(IInputPeer peer, int id, int limit, bool forwardsFirst = false, IReaction? reaction = null, string? offset = null, CancellationToken ct = default)
    {
        var req = new StoriesGetStoryReactionsListFunc
        {
            Peer = peer,
            Id = id,
            Limit = limit,
            ForwardsFirst = forwardsFirst,
            Reaction = reaction,
            Offset = offset,
        };
        return _client.CallAsync(req, ct);
    }
}
