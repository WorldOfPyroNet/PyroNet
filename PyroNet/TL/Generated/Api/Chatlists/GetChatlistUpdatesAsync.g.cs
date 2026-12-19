using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChatlistsApi
{
    public Task<IChatlistsChatlistUpdates> GetChatlistUpdatesAsync(IInputChatlist chatlist, CancellationToken ct = default)
    {
        var req = new ChatlistsGetChatlistUpdatesFunc
        {
            Chatlist = chatlist,
        };
        return _client.CallAsync(req, ct);
    }
}
