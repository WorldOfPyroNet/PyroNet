using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> UpdateNotifySettingsAsync(IInputNotifyPeer peer, IInputPeerNotifySettings settings, CancellationToken ct = default)
    {
        var req = new AccountUpdateNotifySettingsFunc
        {
            Peer = peer,
            Settings = settings,
        };
        return _client.CallAsync(req, ct);
    }
}
