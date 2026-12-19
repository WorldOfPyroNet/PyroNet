using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesQuickReplies> GetQuickRepliesAsync(long hash, CancellationToken ct = default)
    {
        var req = new MessagesGetQuickRepliesFunc
        {
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
