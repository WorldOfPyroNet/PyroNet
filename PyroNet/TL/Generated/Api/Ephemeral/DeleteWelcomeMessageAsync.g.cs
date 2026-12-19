using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class EphemeralApi
{
    public Task<bool> DeleteWelcomeMessageAsync(IInputPeer peer, int id, CancellationToken ct = default)
    {
        var req = new EphemeralDeleteWelcomeMessageFunc
        {
            Peer = peer,
            Id = id,
        };
        return _client.CallAsync(req, ct);
    }
}
