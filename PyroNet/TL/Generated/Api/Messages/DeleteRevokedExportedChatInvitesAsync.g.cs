using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> DeleteRevokedExportedChatInvitesAsync(IInputPeer peer, IInputUser adminId, CancellationToken ct = default)
    {
        var req = new MessagesDeleteRevokedExportedChatInvitesFunc
        {
            Peer = peer,
            AdminId = adminId,
        };
        return _client.CallAsync(req, ct);
    }
}
