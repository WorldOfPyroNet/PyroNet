using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesAffectedHistory> DeleteSavedHistoryAsync(IInputPeer peer, int maxId, IInputPeer? parentPeer = null, int? minDate = null, int? maxDate = null, CancellationToken ct = default)
    {
        var req = new MessagesDeleteSavedHistoryFunc
        {
            Peer = peer,
            MaxId = maxId,
            ParentPeer = parentPeer,
            MinDate = minDate,
            MaxDate = maxDate,
        };
        return _client.CallAsync(req, ct);
    }
}
