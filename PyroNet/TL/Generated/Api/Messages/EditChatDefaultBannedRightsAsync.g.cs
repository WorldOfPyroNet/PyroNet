using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IUpdates> EditChatDefaultBannedRightsAsync(IInputPeer peer, IChatBannedRights bannedRights, CancellationToken ct = default)
    {
        var req = new MessagesEditChatDefaultBannedRightsFunc
        {
            Peer = peer,
            BannedRights = bannedRights,
        };
        return _client.CallAsync(req, ct);
    }
}
