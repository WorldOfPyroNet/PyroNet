using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class CommunitiesApi
{
    public Task<bool> ToggleAllPeerLinkRequestApprovalAsync(IInputChannel community, bool reject = false, CancellationToken ct = default)
    {
        var req = new CommunitiesToggleAllPeerLinkRequestApprovalFunc
        {
            Community = community,
            Reject = reject,
        };
        return _client.CallAsync(req, ct);
    }
}
