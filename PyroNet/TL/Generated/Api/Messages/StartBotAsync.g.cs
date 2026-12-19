using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> StartBotAsync(IInputUser bot, IInputPeer peer, long randomId, string startParam, CancellationToken ct = default)
    {
        var req = new MessagesStartBotFunc
        {
            Bot = bot,
            Peer = peer,
            RandomId = randomId,
            StartParam = startParam,
        };
        return _client.CallAsync(req, ct);
    }
}
