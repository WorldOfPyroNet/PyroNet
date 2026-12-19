using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChatlistsApi
{
    public Task<IUpdates> JoinChatlistUpdatesAsync(IInputChatlist chatlist, List<IInputPeer> peers, CancellationToken ct = default)
    {
        var req = new ChatlistsJoinChatlistUpdatesFunc
        {
            Chatlist = chatlist,
            Peers = peers,
        };
        return _client.CallAsync(req, ct);
    }
}
