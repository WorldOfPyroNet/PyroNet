using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class EphemeralApi
{
    public Task<bool> DeleteMessageAsync(IInputUser receiverId, int id, IInputPeer? peer = null, CancellationToken ct = default)
    {
        var req = new EphemeralDeleteMessageFunc
        {
            ReceiverId = receiverId,
            Id = id,
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
