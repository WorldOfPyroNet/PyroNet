using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<IPeerNotifySettings> GetNotifySettingsAsync(IInputNotifyPeer peer, CancellationToken ct = default)
    {
        var req = new AccountGetNotifySettingsFunc
        {
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
