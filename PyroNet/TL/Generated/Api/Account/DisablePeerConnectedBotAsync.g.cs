using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> DisablePeerConnectedBotAsync(IInputPeer peer, CancellationToken ct = default)
    {
        var req = new AccountDisablePeerConnectedBotFunc
        {
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
