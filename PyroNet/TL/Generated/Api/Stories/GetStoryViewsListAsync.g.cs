using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<IStoriesStoryViewsList> GetStoryViewsListAsync(IInputPeer peer, int id, string offset, int limit, bool justContacts = false, bool reactionsFirst = false, bool forwardsFirst = false, string? q = null, CancellationToken ct = default)
    {
        var req = new StoriesGetStoryViewsListFunc
        {
            Peer = peer,
            Id = id,
            Offset = offset,
            Limit = limit,
            JustContacts = justContacts,
            ReactionsFirst = reactionsFirst,
            ForwardsFirst = forwardsFirst,
            Q = q,
        };
        return _client.CallAsync(req, ct);
    }
}
