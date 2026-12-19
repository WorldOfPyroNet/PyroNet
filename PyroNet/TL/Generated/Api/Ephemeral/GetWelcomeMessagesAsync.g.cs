using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class EphemeralApi
{
    public Task<IEphemeralWelcomeMessages> GetWelcomeMessagesAsync(IInputPeer peer, long hash, CancellationToken ct = default)
    {
        var req = new EphemeralGetWelcomeMessagesFunc
        {
            Peer = peer,
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
