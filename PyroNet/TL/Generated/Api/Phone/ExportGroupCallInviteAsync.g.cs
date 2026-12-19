using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IPhoneExportedGroupCallInvite> ExportGroupCallInviteAsync(IInputGroupCall call, bool canSelfUnmute = false, CancellationToken ct = default)
    {
        var req = new PhoneExportGroupCallInviteFunc
        {
            Call = call,
            CanSelfUnmute = canSelfUnmute,
        };
        return _client.CallAsync(req, ct);
    }
}
