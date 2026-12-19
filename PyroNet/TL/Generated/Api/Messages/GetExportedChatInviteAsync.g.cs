using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesExportedChatInvite> GetExportedChatInviteAsync(IInputPeer peer, string link, CancellationToken ct = default)
    {
        var req = new MessagesGetExportedChatInviteFunc
        {
            Peer = peer,
            Link = link,
        };
        return _client.CallAsync(req, ct);
    }
}
