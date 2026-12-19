using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesChatInviteImporters> GetChatInviteImportersAsync(IInputPeer peer, int offsetDate, IInputUser offsetUser, int limit, bool requested = false, bool subscriptionExpired = false, string? link = null, string? q = null, CancellationToken ct = default)
    {
        var req = new MessagesGetChatInviteImportersFunc
        {
            Peer = peer,
            OffsetDate = offsetDate,
            OffsetUser = offsetUser,
            Limit = limit,
            Requested = requested,
            SubscriptionExpired = subscriptionExpired,
            Link = link,
            Q = q,
        };
        return _client.CallAsync(req, ct);
    }
}
