using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IWebViewMessageSent> SendWebViewResultMessageAsync(string botQueryId, IInputBotInlineResult result, CancellationToken ct = default)
    {
        var req = new MessagesSendWebViewResultMessageFunc
        {
            BotQueryId = botQueryId,
            Result = result,
        };
        return _client.CallAsync(req, ct);
    }
}
