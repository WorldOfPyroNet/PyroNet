using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class EphemeralApi
{
    public Task<bool> DeleteAllWelcomeMessagesAsync(IInputPeer peer, CancellationToken ct = default)
    {
        var req = new EphemeralDeleteAllWelcomeMessagesFunc
        {
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
