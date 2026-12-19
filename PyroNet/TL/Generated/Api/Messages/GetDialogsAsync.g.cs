using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesDialogs> GetDialogsAsync(int offsetDate, int offsetId, IInputPeer offsetPeer, int limit, long hash, bool excludePinned = false, int? folderId = null, CancellationToken ct = default)
    {
        var req = new MessagesGetDialogsFunc
        {
            OffsetDate = offsetDate,
            OffsetId = offsetId,
            OffsetPeer = offsetPeer,
            Limit = limit,
            Hash = hash,
            ExcludePinned = excludePinned,
            FolderId = folderId,
        };
        return _client.CallAsync(req, ct);
    }
}
