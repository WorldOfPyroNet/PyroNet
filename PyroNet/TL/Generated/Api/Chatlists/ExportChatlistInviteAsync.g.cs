using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChatlistsApi
{
    public Task<IChatlistsExportedChatlistInvite> ExportChatlistInviteAsync(IInputChatlist chatlist, string title, List<IInputPeer> peers, CancellationToken ct = default)
    {
        var req = new ChatlistsExportChatlistInviteFunc
        {
            Chatlist = chatlist,
            Title = title,
            Peers = peers,
        };
        return _client.CallAsync(req, ct);
    }
}
