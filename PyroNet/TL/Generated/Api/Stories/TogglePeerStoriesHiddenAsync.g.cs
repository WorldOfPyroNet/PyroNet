using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class StoriesApi
{
    public Task<bool> TogglePeerStoriesHiddenAsync(IInputPeer peer, bool hidden, CancellationToken ct = default)
    {
        var req = new StoriesTogglePeerStoriesHiddenFunc
        {
            Peer = peer,
            Hidden = hidden,
        };
        return _client.CallAsync(req, ct);
    }
}
