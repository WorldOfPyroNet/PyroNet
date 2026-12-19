using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> InviteToGroupCallAsync(IInputGroupCall call, List<IInputUser> users, CancellationToken ct = default)
    {
        var req = new PhoneInviteToGroupCallFunc
        {
            Call = call,
            Users = users,
        };
        return _client.CallAsync(req, ct);
    }
}
