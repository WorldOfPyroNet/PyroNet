using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class CommunitiesApi
{
    public Task<IUpdates> ToggleCommunityCollapsedInDialogsAsync(IInputChannel community, bool collapsed = false, CancellationToken ct = default)
    {
        var req = new CommunitiesToggleCommunityCollapsedInDialogsFunc
        {
            Community = community,
            Collapsed = collapsed,
        };
        return _client.CallAsync(req, ct);
    }
}
