using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesSavedDialogs> GetSavedDialogsAsync(int offsetDate, int offsetId, IInputPeer offsetPeer, int limit, long hash, bool excludePinned = false, IInputPeer? parentPeer = null, CancellationToken ct = default)
    {
        var req = new MessagesGetSavedDialogsFunc
        {
            OffsetDate = offsetDate,
            OffsetId = offsetId,
            OffsetPeer = offsetPeer,
            Limit = limit,
            Hash = hash,
            ExcludePinned = excludePinned,
            ParentPeer = parentPeer,
        };
        return _client.CallAsync(req, ct);
    }
}
