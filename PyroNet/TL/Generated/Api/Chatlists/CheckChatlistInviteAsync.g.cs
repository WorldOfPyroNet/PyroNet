using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChatlistsApi
{
    public Task<IChatlistsChatlistInvite> CheckChatlistInviteAsync(string slug, CancellationToken ct = default)
    {
        var req = new ChatlistsCheckChatlistInviteFunc
        {
            Slug = slug,
        };
        return _client.CallAsync(req, ct);
    }
}
