using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class ChatlistsApi
{
    public Task<List<IPeer>> GetLeaveChatlistSuggestionsAsync(IInputChatlist chatlist, CancellationToken ct = default)
    {
        var req = new ChatlistsGetLeaveChatlistSuggestionsFunc
        {
            Chatlist = chatlist,
        };
        return _client.CallAsync(req, ct);
    }
}
