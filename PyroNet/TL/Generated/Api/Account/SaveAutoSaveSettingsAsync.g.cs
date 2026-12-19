using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class AccountApi
{
    public Task<bool> SaveAutoSaveSettingsAsync(IAutoSaveSettings settings, bool users = false, bool chats = false, bool broadcasts = false, IInputPeer? peer = null, CancellationToken ct = default)
    {
        var req = new AccountSaveAutoSaveSettingsFunc
        {
            Settings = settings,
            Users = users,
            Chats = chats,
            Broadcasts = broadcasts,
            Peer = peer,
        };
        return _client.CallAsync(req, ct);
    }
}
