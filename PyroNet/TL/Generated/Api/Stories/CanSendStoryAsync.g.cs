using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<IStoriesCanSendStoryCount> CanSendStoryAsync(IInputPeer peer, CancellationToken ct = default)
    {
        var req = new StoriesCanSendStoryFunc
        {
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
