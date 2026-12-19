using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesChatAdminsWithInvites> GetAdminsWithInvitesAsync(IInputPeer peer, CancellationToken ct = default)
    {
        var req = new MessagesGetAdminsWithInvitesFunc
        {
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
