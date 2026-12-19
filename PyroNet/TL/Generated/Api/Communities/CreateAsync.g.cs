using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class CommunitiesApi
{
    public Task<IUpdates> CreateAsync(string title, IInputPeer peer, bool hidden = false, string? about = null, CancellationToken ct = default)
    {
        var req = new CommunitiesCreateFunc
        {
            Title = title,
            Peer = peer,
            Hidden = hidden,
            About = about,
        };
        return _client.CallAsync(req, ct);
    }
}
