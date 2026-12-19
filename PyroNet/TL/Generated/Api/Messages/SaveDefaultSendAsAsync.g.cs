using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> SaveDefaultSendAsAsync(IInputPeer peer, IInputPeer sendAs, CancellationToken ct = default)
    {
        var req = new MessagesSaveDefaultSendAsFunc
        {
            Peer = peer,
            SendAs = sendAs,
        };
        return _client.CallAsync(req, ct);
    }
}
