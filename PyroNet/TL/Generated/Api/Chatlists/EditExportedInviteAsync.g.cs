using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChatlistsApi
{
    public Task<IExportedChatlistInvite> EditExportedInviteAsync(IInputChatlist chatlist, string slug, string? title = null, List<IInputPeer>? peers = null, CancellationToken ct = default)
    {
        var req = new ChatlistsEditExportedInviteFunc
        {
            Chatlist = chatlist,
            Slug = slug,
            Title = title,
            Peers = peers,
        };
        return _client.CallAsync(req, ct);
    }
}
