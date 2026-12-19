using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IInputBotInlineMessageID> SetBotGuestChatResultAsync(long queryId, IInputBotInlineResult result, CancellationToken ct = default)
    {
        var req = new MessagesSetBotGuestChatResultFunc
        {
            QueryId = queryId,
            Result = result,
        };
        return _client.CallAsync(req, ct);
    }
}
