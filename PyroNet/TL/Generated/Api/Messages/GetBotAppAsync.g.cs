using PyroNet;
using PyroNet.TL;

namespace PyroNet.TL.Schema;

public sealed partial class MessagesApi
{
    public Task<IMessagesBotApp> GetBotAppAsync(IInputBotApp app, long hash, CancellationToken ct = default)
    {
        var req = new MessagesGetBotAppFunc
        {
            App = app,
            Hash = hash,
        };
        return _client.CallAsync(req, ct);
    }
}
