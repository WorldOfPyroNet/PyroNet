using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class CommunitiesApi
{
    public Task<bool> TogglePeerLinkRequestApprovalAsync(IInputChannel community, IInputPeer peer, bool reject = false, CancellationToken ct = default)
    {
        var req = new CommunitiesTogglePeerLinkRequestApprovalFunc
        {
            Community = community,
            Peer = peer,
            Reject = reject,
        };
        return _client.CallAsync(req, ct);
    }
}
