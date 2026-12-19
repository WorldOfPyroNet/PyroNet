using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IAttachMenuBotsBot> GetAttachMenuBotAsync(IInputUser bot, CancellationToken ct = default)
    {
        var req = new MessagesGetAttachMenuBotFunc
        {
            Bot = bot,
        };
        return _client.CallAsync(req, ct);
    }
}
