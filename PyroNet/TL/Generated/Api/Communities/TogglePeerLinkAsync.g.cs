using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class CommunitiesApi
{
    public Task<bool> TogglePeerLinkAsync(IInputChannel community, IInputPeer peer, bool visible = false, bool hidden = false, bool deleted = false, CancellationToken ct = default)
    {
        var req = new CommunitiesTogglePeerLinkFunc
        {
            Community = community,
            Peer = peer,
            Visible = visible,
            Hidden = hidden,
            Deleted = deleted,
        };
        return _client.CallAsync(req, ct);
    }
}
