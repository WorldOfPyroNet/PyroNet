using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class CommunitiesApi
{
    public Task<ICommunitiesPeerLinkRequests> GetPeerLinkRequestsAsync(IInputChannel community, string offset, int limit, CancellationToken ct = default)
    {
        var req = new CommunitiesGetPeerLinkRequestsFunc
        {
            Community = community,
            Offset = offset,
            Limit = limit,
        };
        return _client.CallAsync(req, ct);
    }
}
