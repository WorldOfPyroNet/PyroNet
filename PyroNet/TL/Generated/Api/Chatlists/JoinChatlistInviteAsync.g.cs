using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChatlistsApi
{
    public Task<IUpdates> JoinChatlistInviteAsync(string slug, List<IInputPeer> peers, CancellationToken ct = default)
    {
        var req = new ChatlistsJoinChatlistInviteFunc
        {
            Slug = slug,
            Peers = peers,
        };
        return _client.CallAsync(req, ct);
    }
}
