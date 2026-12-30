using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class FragmentApi
{
    public Task<IFragmentAssignUsernameResult> AssignUsernameAsync(string username, IInputPeer? peer = null, CancellationToken ct = default)
    {
        var req = new FragmentAssignUsernameFunc
        {
            Username = username,
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
