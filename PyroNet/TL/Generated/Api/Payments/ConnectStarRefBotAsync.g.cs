using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class PaymentsApi
{
    public Task<IPaymentsConnectedStarRefBots> ConnectStarRefBotAsync(IInputPeer peer, IInputUser bot, CancellationToken ct = default)
    {
        var req = new PaymentsConnectStarRefBotFunc
        {
            Peer = peer,
            Bot = bot,
        };
        return _client.CallAsync(req, ct);
    }
}
