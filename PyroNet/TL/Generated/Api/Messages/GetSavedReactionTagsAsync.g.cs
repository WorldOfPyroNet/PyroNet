using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesSavedReactionTags> GetSavedReactionTagsAsync(long hash, IInputPeer? peer = null, CancellationToken ct = default)
    {
        var req = new MessagesGetSavedReactionTagsFunc
        {
            Hash = hash,
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
