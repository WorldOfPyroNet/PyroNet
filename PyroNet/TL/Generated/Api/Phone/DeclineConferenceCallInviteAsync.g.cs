using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PhoneApi
{
    public Task<IUpdates> DeclineConferenceCallInviteAsync(int msgId, CancellationToken ct = default)
    {
        var req = new PhoneDeclineConferenceCallInviteFunc
        {
            MsgId = msgId,
        };
        return _client.CallAsync(req, ct);
    }
}
