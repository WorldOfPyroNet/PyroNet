using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> DeleteExportedChatInviteAsync(IInputPeer peer, string link, CancellationToken ct = default)
    {
        var req = new MessagesDeleteExportedChatInviteFunc
        {
            Peer = peer,
            Link = link,
        };
        return _client.CallAsync(req, ct);
    }
}
