using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChatlistsApi
{
    public Task<IChatlistsExportedInvites> GetExportedInvitesAsync(IInputChatlist chatlist, CancellationToken ct = default)
    {
        var req = new ChatlistsGetExportedInvitesFunc
        {
            Chatlist = chatlist,
        };
        return _client.CallAsync(req, ct);
    }
}
