using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesAffectedFoundMessages> DeletePhoneCallHistoryAsync(bool revoke = false, CancellationToken ct = default)
    {
        var req = new MessagesDeletePhoneCallHistoryFunc
        {
            Revoke = revoke,
        };
        return _client.CallAsync(req, ct);
    }
}
