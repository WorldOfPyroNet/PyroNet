using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChatlistsApi
{
    public Task<bool> DeleteExportedInviteAsync(IInputChatlist chatlist, string slug, CancellationToken ct = default)
    {
        var req = new ChatlistsDeleteExportedInviteFunc
        {
            Chatlist = chatlist,
            Slug = slug,
        };
        return _client.CallAsync(req, ct);
    }
}
