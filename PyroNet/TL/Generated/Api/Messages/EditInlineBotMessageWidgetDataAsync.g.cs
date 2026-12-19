using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<bool> EditInlineBotMessageWidgetDataAsync(IInputBotInlineMessageID id, string? publicData = null, string? chatData = null, CancellationToken ct = default)
    {
        var req = new MessagesEditInlineBotMessageWidgetDataFunc
        {
            Id = id,
            PublicData = publicData,
            ChatData = chatData,
        };
        return _client.CallAsync(req, ct);
    }
}
