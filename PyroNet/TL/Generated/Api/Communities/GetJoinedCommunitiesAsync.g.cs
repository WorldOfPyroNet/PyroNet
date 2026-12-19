using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class CommunitiesApi
{
    public Task<IMessagesChats> GetJoinedCommunitiesAsync(CancellationToken ct = default)
    {
        var req = new CommunitiesGetJoinedCommunitiesFunc
        {
        };
        return _client.CallAsync(req, ct);
    }
}
