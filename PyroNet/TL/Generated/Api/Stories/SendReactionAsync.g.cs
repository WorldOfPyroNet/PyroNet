using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<IUpdates> SendReactionAsync(IInputPeer peer, int storyId, IReaction reaction, bool addToRecent = false, CancellationToken ct = default)
    {
        var req = new StoriesSendReactionFunc
        {
            Peer = peer,
            StoryId = storyId,
            Reaction = reaction,
            AddToRecent = addToRecent,
        };
        return _client.CallAsync(req, ct);
    }
}
