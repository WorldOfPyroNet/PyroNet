using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class BotsApi
{
    public Task<bool> SetCustomVerificationAsync(IInputPeer peer, bool enabled = false, IInputUser? bot = null, ITextWithEntities? customDescription = null, CancellationToken ct = default)
    {
        var req = new BotsSetCustomVerificationFunc
        {
            Peer = peer,
            Enabled = enabled,
            Bot = bot,
            CustomDescription = customDescription,
        };
        return _client.CallAsync(req, ct);
    }
}
