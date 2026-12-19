using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> ToggleConnectedBotPausedAsync(IInputPeer peer, bool paused, CancellationToken ct = default)
    {
        var req = new AccountToggleConnectedBotPausedFunc
        {
            Peer = peer,
            Paused = paused,
        };
        return _client.CallAsync(req, ct);
    }
}
