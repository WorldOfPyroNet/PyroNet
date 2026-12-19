using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesAffectedHistory> DeleteHistoryAsync(IInputPeer peer, int maxId, bool justClear = false, bool revoke = false, int? minDate = null, int? maxDate = null, CancellationToken ct = default)
    {
        var req = new MessagesDeleteHistoryFunc
        {
            Peer = peer,
            MaxId = maxId,
            JustClear = justClear,
            Revoke = revoke,
            MinDate = minDate,
            MaxDate = maxDate,
        };
        return _client.CallAsync(req, ct);
    }
}
