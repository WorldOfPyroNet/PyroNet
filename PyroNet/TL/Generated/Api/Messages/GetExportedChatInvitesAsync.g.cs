using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesExportedChatInvites> GetExportedChatInvitesAsync(IInputPeer peer, IInputUser adminId, int limit, bool revoked = false, int? offsetDate = null, string? offsetLink = null, CancellationToken ct = default)
    {
        var req = new MessagesGetExportedChatInvitesFunc
        {
            Peer = peer,
            AdminId = adminId,
            Limit = limit,
            Revoked = revoked,
            OffsetDate = offsetDate,
            OffsetLink = offsetLink,
        };
        return _client.CallAsync(req, ct);
    }
}
