using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChatlistsApi
{
    public Task<bool> HideChatlistUpdatesAsync(IInputChatlist chatlist, CancellationToken ct = default)
    {
        var req = new ChatlistsHideChatlistUpdatesFunc
        {
            Chatlist = chatlist,
        };
        return _client.CallAsync(req, ct);
    }
}
