using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsConnectedStarRefBots> GetConnectedStarRefBotsAsync(IInputPeer peer, int limit, int? offsetDate = null, string? offsetLink = null, CancellationToken ct = default)
    {
        var req = new PaymentsGetConnectedStarRefBotsFunc
        {
            Peer = peer,
            Limit = limit,
            OffsetDate = offsetDate,
            OffsetLink = offsetLink,
        };
        return _client.CallAsync(req, ct);
    }
}
