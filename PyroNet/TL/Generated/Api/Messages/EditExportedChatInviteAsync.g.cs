using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesExportedChatInvite> EditExportedChatInviteAsync(IInputPeer peer, string link, bool revoked = false, int? expireDate = null, int? usageLimit = null, bool? requestNeeded = null, string? title = null, CancellationToken ct = default)
    {
        var req = new MessagesEditExportedChatInviteFunc
        {
            Peer = peer,
            Link = link,
            Revoked = revoked,
            ExpireDate = expireDate,
            UsageLimit = usageLimit,
            RequestNeeded = requestNeeded,
            Title = title,
        };
        return _client.CallAsync(req, ct);
    }
}
