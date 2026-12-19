using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class EphemeralApi
{
    public Task<IMessagesBotCallbackAnswer> GetCallbackAnswerAsync(IInputPeer peer, int id, byte[]? data = null, CancellationToken ct = default)
    {
        var req = new EphemeralGetCallbackAnswerFunc
        {
            Peer = peer,
            Id = id,
            Data = data,
        };
        return _client.CallAsync(req, ct);
    }
}
