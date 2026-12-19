using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChatlistsApi
{
    public Task<IUpdates> LeaveChatlistAsync(IInputChatlist chatlist, List<IInputPeer> peers, CancellationToken ct = default)
    {
        var req = new ChatlistsLeaveChatlistFunc
        {
            Chatlist = chatlist,
            Peers = peers,
        };
        return _client.CallAsync(req, ct);
    }
}
